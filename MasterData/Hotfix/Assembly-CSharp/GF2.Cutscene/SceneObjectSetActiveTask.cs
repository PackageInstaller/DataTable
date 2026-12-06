using LogEngine;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Timeline;

namespace GF2.Cutscene;

[JDLGJJPAOKN(typeof(NormalActionTrack))]
[HideInMenu]
[CustomStyle("SceneObjectSetActive")]
public class SceneObjectSetActiveTask : NormalTaskBase
{
	public string arg;

	public bool isActive;

	public override void DGFCIHCNDKP(IPMMENMINMA BJNGHCLFJAL)
	{
	}

	public override void HEDCNIKFCDC(IPMMENMINMA BJNGHCLFJAL)
	{
		base.HEDCNIKFCDC(BJNGHCLFJAL);
		string[] array = arg.Split(FOLNGIKNDAM.BBGAPLBKDPF);
		Scene scene = SceneManager.GetSceneByName(array[0]);
		int sceneCount = SceneManager.sceneCount;
		for (int i = 0; i < sceneCount; i++)
		{
			Scene sceneAt = SceneManager.GetSceneAt(i);
			if (sceneAt.name.Contains(array[0]) && sceneAt.IsValid())
			{
				scene = sceneAt;
			}
		}
		if (!scene.IsValid())
		{
			LoggerHelper.Error("当前没有名为" + array[0] + "的场景!");
			IsCompleted = true;
			return;
		}
		Transform transform = GameObject.Find(array[1]).transform;
		for (int j = 2; j < array.Length; j++)
		{
			if (transform != null)
			{
				transform = transform.Find(array[j]);
				continue;
			}
			LoggerHelper.Error("当前没有名为" + array[j - 1] + "的物件!");
			break;
		}
		if (transform != null)
		{
			transform.gameObject.SetActive(isActive);
		}
		IsCompleted = true;
	}
}
