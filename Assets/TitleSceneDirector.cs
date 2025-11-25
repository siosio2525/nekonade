using UnityEngine.SceneManagement;
using UnityEngine;

public class TitleSceneDirector : MonoBehaviour
{
    // šâ‘Î‚É publicAˆø”‚È‚µ
    public void GoToGameScene()
    {
        SceneManager.LoadScene("GameScene");
    }
}
