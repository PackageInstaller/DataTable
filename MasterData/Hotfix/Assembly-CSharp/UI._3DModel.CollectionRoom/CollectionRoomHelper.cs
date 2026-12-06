using System.Collections.Generic;
using CommonFrameWork;
using UnityEngine;

namespace UI._3DModel.CollectionRoom;

public class CollectionRoomHelper : MonoSingleton<CollectionRoomHelper>
{
	public const float UnitWeight = 0.2f;

	public const float UIWidth = 50f;

	public const uint MaxAreaIndex = 255u;

	public const string HandmadePropAnimName = "c_{0}_slg_Handmade.anim";

	[SerializeField]
	public CollectionRoomObjManager CollectionRoomObjManager;

	[SerializeField]
	public CollectionRoomCameraManager CollectionRoomCameraManager;

	[SerializeField]
	public GameObject ArtNode;

	[SerializeField]
	public GameObject LightSetting;

	[SerializeField]
	public GameObject ReflectionPlane;

	[SerializeField]
	public GameObject EmissionGroup;

	private Material CEIDFONHFOG;

	public bool m_IsDragging;

	private List<MeshRenderer> NBBCLIDMKMD = new List<MeshRenderer>();

	public void NHGBIGJNEIN()
	{
		if (CEIDFONHFOG != null)
		{
			Singleton<AHLDGDCHIPA>.Instance.DEAGFOOGAHP(CEIDFONHFOG);
			CEIDFONHFOG = null;
		}
	}

	public override void Awake()
	{
		base.Awake();
		if (null != CollectionRoomObjManager)
		{
			CollectionRoomObjManager.JLKCLNKNGPK(ArtNode);
		}
		if (null != CollectionRoomCameraManager)
		{
			CollectionRoomCameraManager.JLKCLNKNGPK(ArtNode);
		}
	}

	public void KBPNLPGNDNK(bool IDJOLHPECMD)
	{
		CollectionRoomObjManager.KBPNLPGNDNK(IDJOLHPECMD);
		CollectionRoomCameraManager.KBPNLPGNDNK(IDJOLHPECMD);
		CMOONEGKGPF(IDJOLHPECMD);
	}

	public void LCHLCMBHFBA(bool NMBFAHLNFFF)
	{
		ReflectionPlane.KJKHOEOBEPE(NMBFAHLNFFF);
	}

	public void ENLINPAPIIF(uint OHALKMECEIG)
	{
		if (null == EmissionGroup)
		{
			return;
		}
		if (NBBCLIDMKMD == null || NBBCLIDMKMD.Count <= 0)
		{
			JLKLKEHCBBN();
		}
		FADCCCMEAGF dataById = LKPKEOCIFAI.KLEDGHPGDFA.GetDataById(OHALKMECEIG);
		if (dataById == null)
		{
			return;
		}
		string text = dataById.KFEDMEIDALM;
		if (text.Equals(NBBCLIDMKMD.get_Item(0).material.name))
		{
			return;
		}
		NHGBIGJNEIN();
		CEIDFONHFOG = Singleton<JIHMNDGPNMF>.Instance.DFGMIHPMBGE(text);
		if (null == CEIDFONHFOG)
		{
			return;
		}
		foreach (MeshRenderer item in NBBCLIDMKMD)
		{
			if (!CEIDFONHFOG.name.Equals(item.material.name))
			{
				item.material = CEIDFONHFOG;
			}
		}
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		NHGBIGJNEIN();
	}

	private void JLKLKEHCBBN()
	{
		NBBCLIDMKMD = new List<MeshRenderer>();
		if (null == EmissionGroup)
		{
			return;
		}
		for (int i = 0; i < EmissionGroup.transform.childCount; i++)
		{
			MeshRenderer component = EmissionGroup.transform.GetChild(i).GetComponent<MeshRenderer>();
			if (null != component)
			{
				NBBCLIDMKMD.Add(component);
			}
		}
	}

	public void CMOONEGKGPF(bool NMBFAHLNFFF)
	{
		LightSetting.KJKHOEOBEPE(!NMBFAHLNFFF);
	}
}
