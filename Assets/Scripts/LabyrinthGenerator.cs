using System;
using System.Text;
using UnityEngine;
using Random = UnityEngine.Random;

public class LabyrinthGenerator : MonoBehaviour
{
    public readonly int[,] AllPossibleDirections = { {0, -1}, {0, +1}, {-1, 0}, {+1, 0} };
    
    private readonly int[,] _labyrinth = new int[3, 5];

    [SerializeField] private GameObject wallPrefab;

    private void Awake()
    {
        ResetLabyrinth();
    }

    public void ResetLabyrinth()
    {
        // Set all fields to -2 (Unassigned)
        for(var i = 0; i < _labyrinth.GetLength(0); i++)
        {
            for (var j = 0; j < _labyrinth.GetLength(1); j++)
            {
                _labyrinth[i, j] = -2; // Not -1 because it makes building the walls between fields easier
            }
        }
    }

    public void GenerateLabyrinthRecursively(int[] currentField, int[,] possibleDirections, int counter)
    {
        _labyrinth[currentField[0], currentField[1]] = counter;
        
        // Field blocked in every direction
        if (possibleDirections.GetLength(0) == 0)
        {
            return;
        }

        // Random index of PossibleDirections Array
        var direction = Random.Range(0, possibleDirections.GetLength(0));
        
        // New field coordinates
        int[] newField = { currentField[0] + possibleDirections[direction, 0], currentField[1] + possibleDirections[direction, 1] };

        if (newField[0] < 0 || newField[0] >= _labyrinth.GetLength(0) ||
            newField[1] < 0 || newField[1] >= _labyrinth.GetLength(1) ||
            _labyrinth[newField[0], newField[1]] != -2)
        {
            var newPossibleDirections = RemoveIndexFrom2DArray(direction, possibleDirections);
            
            GenerateLabyrinthRecursively(currentField, newPossibleDirections, counter);
        }
        else
        {
            GenerateLabyrinthRecursively(newField, AllPossibleDirections, counter + 1);
        }
    }

    public void PrintLabyrinth()
    {
        var labyrinthString = new StringBuilder("Labyrinth:\n");
        
        for(var i = 0; i < _labyrinth.GetLength(0); i++)
        {
            for (var j = 0; j < _labyrinth.GetLength(1); j++)
            {
                labyrinthString.Append("[" + _labyrinth[i, j] + "] ");
            }

            labyrinthString.Append("\n");
        }
        
        Debug.Log(labyrinthString);
    }

    private static int[,] RemoveIndexFrom2DArray(int index, int[,] array)
    {
        // Delete index (direction) from PossibleDirections
        var newArray = new int[array.GetLength(0) - 1, array.GetLength(1)];

        // This is the index which only counts up if an element in NewArray is assigned
        var newIndex = 0;
            
        // This i counts up but skips one element in Array which shouldn't be in NewArray
        for (var i = 0; i < array.GetLength(0); i++)
        {
            if (i == index) continue; // Continue doesn't break whole loop, but one iteration and continues with next i
            
            for (var j = 0; j < array.GetLength(1); j++)
            {
                newArray[newIndex, j] = array[i, j];
            }

            newIndex++;
        }

        return newArray;
    }

    public void DeleteLabyrinth()
    {
        for (var i = 0; i < transform.childCount; i++)
        {
            var child = transform.GetChild(i);
            Destroy(child.gameObject);
        }
    }
    
    public void BuildLabyrinth()
    {
        // Build borders
        for (var i = 0; i < _labyrinth.GetLength(0) * 2 - 1; i++)
        {
            Instantiate(wallPrefab, new Vector3(i, 1, -1), Quaternion.identity, transform);
        }

        for (var i = 0; i < _labyrinth.GetLength(1) * 2 - 1; i++)
        {
            Instantiate(wallPrefab, new Vector3(-1, 1, i), Quaternion.identity, transform);
        }
        
        for (var i = 0; i < _labyrinth.GetLength(0) * 2 - 1; i++)
        {
            Instantiate(wallPrefab, new Vector3(i, 1, _labyrinth.GetLength(1) * 2 - 1), Quaternion.identity, transform);
        }

        for (var i = 0; i < _labyrinth.GetLength(1) * 2 - 1; i++)
        {
            Instantiate(wallPrefab, new Vector3(_labyrinth.GetLength(0) * 2 - 1, 1, i), Quaternion.identity, transform);
        }

        Instantiate(wallPrefab, new Vector3(-1, 1, -1), Quaternion.identity, transform);
        Instantiate(wallPrefab, new Vector3(-1, 1, _labyrinth.GetLength(1) * 2 - 1), Quaternion.identity, transform);
        Instantiate(wallPrefab, new Vector3(_labyrinth.GetLength(0) * 2 - 1, 1, -1), Quaternion.identity, transform);
        Instantiate(wallPrefab, new Vector3(_labyrinth.GetLength(0) * 2 - 1, 1, _labyrinth.GetLength(1) * 2 - 1), Quaternion.identity, transform);

        // Build fill crossings
        for (var i = 0; i < _labyrinth.GetLength(0) * 2 - 1; i++)
        {
            for (var j = 0; j < _labyrinth.GetLength(1) * 2 - 1; j++)
            {
                if (i % 2 != 0 && j % 2 != 0)
                {
                    Instantiate(wallPrefab, new Vector3(i, 1, j), Quaternion.identity, transform);
                }
            }
        }

        // Block paths
        for (var i = 0; i < _labyrinth.GetLength(0); i++)
        {
            for (var j = 0; j < _labyrinth.GetLength(1); j++)
            {
                if (i < _labyrinth.GetLength(0) - 1)
                {
                    if (Math.Abs(_labyrinth[i + 1, j] - _labyrinth[i, j]) > 1)
                    {
                        Instantiate(wallPrefab, new Vector3(i * 2 + 1, 1, j * 2), Quaternion.identity, transform);
                    }
                }
                
                if (j < _labyrinth.GetLength(1) - 1)
                {
                    if (Math.Abs(_labyrinth[i, j + 1] - _labyrinth[i, j]) > 1)
                    {
                        Instantiate(wallPrefab, new Vector3(i * 2, 1, j * 2 + 1), Quaternion.identity, transform);
                    }
                }
            }
        }
    }

    public int[] FindGoalField()
    {
        var maxValue = -10;
        var goalField = new [] { 0, 0 };
        
        for (var i = 0; i < _labyrinth.GetLength(0); i++)
        {
            for (var j = 0; j < _labyrinth.GetLength(1); j++)
            {
                if (_labyrinth[i, j] > maxValue)
                {
                    maxValue = _labyrinth[i, j];
                    goalField = new [] {i, j};
                }
            }
        }
        
        return goalField;
    }
}
