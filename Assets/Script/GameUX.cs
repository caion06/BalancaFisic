using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameUX : MonoBehaviour
{
    public List<GameObject> blocks;
    public List<GameObject> columnInGame;
    public GameObject column;
    public GameObject board;

    public void ButtonBlock5gk()
    {
        Instantiate(blocks[0], new Vector3(-5f, 4f, 0f), Quaternion.identity);
    }

    public void ButtonReset()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void ToggleColumn(bool value)
    {
        if (value)
        {
            board.transform.localEulerAngles = Vector3.zero;

            columnInGame[0] = Instantiate(column, new Vector3(-3f, -2f, 0f), Quaternion.identity);
            columnInGame[1] = Instantiate(column, new Vector3(3f, -2f, 0f), Quaternion.identity);
        }
        else
        {
            Destroy(columnInGame[0]);
            Destroy(columnInGame[1]);
        }
    }
}
