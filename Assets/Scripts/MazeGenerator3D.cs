using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MazeGenerator : MonoBehaviour
{
    [Header("迷宫尺寸")]
    public int width = 22;
    public int height = 16;
    [Header("直接拖层级里的方块，不用预制体")]
    public Transform wallObj;
    public Transform floorObj;
    [Header("单个格子大小")]
    public float cellSize = 3f;

    private int[,] mazeMap;

    void Start()
    {
        GenerateMazeData();
        DrawMazeScene();
    }

    void GenerateMazeData()
    {
        mazeMap = new int[width, height];
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                mazeMap[x, y] = 1;
            }
        }

        Stack<Vector2Int> pathStack = new Stack<Vector2Int>();
        Vector2Int startPos = new Vector2Int(1, 1);
        mazeMap[startPos.x, startPos.y] = 0;
        pathStack.Push(startPos);

        Vector2Int[] dirs =
        {
            new Vector2Int(0, 2),
            new Vector2Int(2, 0),
            new Vector2Int(0, -2),
            new Vector2Int(-2, 0)
        };

        while (pathStack.Count > 0)
        {
            Vector2Int current = pathStack.Peek();
            List<Vector2Int> validDir = new List<Vector2Int>();

            foreach (Vector2Int d in dirs)
            {
                int nx = current.x + d.x;
                int ny = current.y + d.y;
                if (nx > 0 && nx < width - 1 && ny > 0 && ny < height - 1 && mazeMap[nx, ny] == 1)
                {
                    validDir.Add(d);
                }
            }

            if (validDir.Count > 0)
            {
                Vector2Int randDir = validDir[Random.Range(0, validDir.Count)];
                Vector2Int midCell = current + new Vector2Int(randDir.x / 2, randDir.y / 2);
                Vector2Int nextCell = current + randDir;

                mazeMap[midCell.x, midCell.y] = 0;
                mazeMap[nextCell.x, nextCell.y] = 0;
                pathStack.Push(nextCell);
            }
            else
            {
                pathStack.Pop();
            }
        }
    }

    void DrawMazeScene()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Vector3 worldPos = new Vector3(x * cellSize, 0, y * cellSize);
                Instantiate(floorObj, worldPos, Quaternion.identity, transform);
                if (mazeMap[x, y] == 1)
                {
                    Instantiate(wallObj, worldPos + new Vector3(0, 1.5f, 0), Quaternion.identity, transform);
                }
            }
        }
    }
}