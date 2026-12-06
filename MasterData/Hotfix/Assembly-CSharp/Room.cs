using System.Runtime.CompilerServices;
using Cinemachine;
using CommonFrameWork;
using GF2.Message;
using Hocold;
using UnityEngine;
using UnityEngine.Events;

public class Room : HocoldSceneObjBase
{
	private CinemachineConfiner GPKKNBIAHKB;

	private CinemachineImpulseListener FGNENDIPBHM;

	public UnityEvent OnTriggerEnterEvent;

	public UnityEvent OnTriggerExitEvent;

	private PolygonCollider2D NKCNMDMKKNB;

	private Bounds DFADCJIPDON;

	public bool isLastRoom;

	public bool nextToLastRoom;

	public bool isBossStartRoom;

	public int index;

	[CompilerGenerated]
	private void NFKJDIIMMGG()
	{
		GPKKNBIAHKB.gameObject.SetActive(value: false);
		FGNENDIPBHM.gameObject.SetActive(value: false);
	}

	protected override void LPGHBBNLIFA()
	{
		base.LPGHBBNLIFA();
		GPKKNBIAHKB = GetComponentInChildren<CinemachineConfiner>();
		FGNENDIPBHM = GetComponentInChildren<CinemachineImpulseListener>();
		GPKKNBIAHKB.gameObject.SetActive(value: false);
		FGNENDIPBHM.gameObject.SetActive(value: false);
		OnTriggerEnterEvent.AddListener(() =>
		{
			GPKKNBIAHKB.gameObject.SetActive(value: true);
			FGNENDIPBHM.gameObject.SetActive(value: true);
		});
		OnTriggerExitEvent.AddListener(() =>
		{
			GPKKNBIAHKB.gameObject.SetActive(value: false);
			FGNENDIPBHM.gameObject.SetActive(value: false);
		});
		NKCNMDMKKNB = GetComponentInChildren<PolygonCollider2D>();
	}

	protected override void MOGPIFJAKJG()
	{
		DFADCJIPDON = NKCNMDMKKNB.bounds;
		base.MOGPIFJAKJG();
		if (isLastRoom)
		{
			Singleton<BIBCPMMNDLB>.Instance.NBHMHMBKFDF("End Room");
		}
		else if (index >= 1)
		{
			Singleton<BIBCPMMNDLB>.Instance.NBHMHMBKFDF("Zero Lives OST WIP 5");
		}
		if (!MonoSingleton<Level>.IMEHFOJFKKB.isLastRoom || !nextToLastRoom)
		{
			OnTriggerEnterEvent.Invoke();
			MonoSingleton<Level>.IMEHFOJFKKB.isLastRoom = isLastRoom;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.enchant_Value = 0f;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.isSound = false;
			Singleton<MessageSystemEx>.Instance.SendMessage(GMFEMMMMMKG.hocoldQuickFade, null, null);
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.Boss_min = DFADCJIPDON.min.x;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.Boss_max = DFADCJIPDON.max.x;
			MonoSingleton<HocoldGameManager>.IMEHFOJFKKB.player.NEHLBPDOPMF();
		}
	}

	protected override void MHOBNMPGEOE()
	{
		base.MHOBNMPGEOE();
		OnTriggerExitEvent.Invoke();
	}

	public unsafe Room()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		Unsafe.Write((void*)(nint)/*Error near IL_0003: Stack underflow*/, /*Error near IL_0003: Stack underflow*/);
		if (/*Error near IL_0006: Stack underflow*/ < /*Error near IL_0003: ldloc 1 (out-of-bounds)*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	[CompilerGenerated]
	private void NKOPDPIKEAN()
	{
		GPKKNBIAHKB.gameObject.SetActive(value: true);
		FGNENDIPBHM.gameObject.SetActive(value: true);
	}
}
