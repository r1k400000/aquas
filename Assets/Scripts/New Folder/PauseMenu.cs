using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour {

	public GameObject ui;

	public string menuSceneName = "MainMenuScene"; // [MODIFIKASI] nama scene disesuaikan

	// [MODIFIKASI] SceneFader dihapus karena tidak ada di project ini

	void Update ()
	{
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
		{
			Toggle();
		}
	}

	public void Toggle ()
	{
		ui.SetActive(!ui.activeSelf);

		if (ui.activeSelf)
		{
			Time.timeScale = 0f;
			Cursor.lockState = CursorLockMode.None; // [MODIFIKASI] kursor muncul saat pause
			Cursor.visible = true;                  // [MODIFIKASI]
		} else
		{
			Time.timeScale = 1f;
			Cursor.lockState = CursorLockMode.Locked; // [MODIFIKASI] kursor terkunci lagi
			Cursor.visible = false;                   // [MODIFIKASI]
		}
	}

	public void Retry ()
	{
		Toggle();
		SceneManager.LoadScene(SceneManager.GetActiveScene().name); // [MODIFIKASI] tanpa SceneFader
	}

	public void Menu ()
	{
		Toggle();
		Cursor.lockState = CursorLockMode.None; // [MODIFIKASI] kursor harus muncul di menu utama
		Cursor.visible = true;                  // [MODIFIKASI]
		SceneManager.LoadScene(menuSceneName);  // [MODIFIKASI] tanpa SceneFader
	}

}