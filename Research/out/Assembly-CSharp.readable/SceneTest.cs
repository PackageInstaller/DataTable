using System.Collections;
using BlackJack.ProjectU.UI;
using UnityEngine;

public class SceneTest : MonoBehaviour
{
	private string msUrl = "http://120.27.227.242:8889/ConfigTestArea/ServerList.txt";

	private IEnumerator Start()
	{
		WWW www = new WWW(msUrl);
		yield return www;
		new LoginUIServerInfo().ParseServerList(www.text);
	}

	private void Update()
	{
	}
}
