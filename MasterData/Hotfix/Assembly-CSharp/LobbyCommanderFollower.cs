using CommonFrameWork;
using Lobby.World;
using UnityEngine;

public class LobbyCommanderFollower : MonoBehaviour
{
	[Header("离地高度偏移")]
	public float heightOffset = 0.01f;

	[Tooltip("在大休息室自动检测指挥官位置并跟随，未找到指挥官则无效")]
	[Header("检测时间间隔")]
	public float triggerInterval = 0.1f;

	private float IGGJIGCDGHA;

	private void Update()
	{
		IGGJIGCDGHA += Time.deltaTime;
		if (!(IGGJIGCDGHA < triggerInterval))
		{
			IGGJIGCDGHA = 0f;
			Transform transform = MonoSingleton<LobbyHelper>.IMEHFOJFKKB?.ModelMgr?.LBOBFOJNCCN();
			if (transform != null)
			{
				base.transform.position = transform.position + Vector3.up * heightOffset;
				base.transform.rotation = transform.rotation;
			}
		}
	}
}
