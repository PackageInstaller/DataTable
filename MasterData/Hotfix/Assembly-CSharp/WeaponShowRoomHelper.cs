using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class WeaponShowRoomHelper : MonoSingleton<WeaponShowRoomHelper>
{
	[CompilerGenerated]
	private WeaponShowRoomObjManager KPABDDGKONH__BackingField;

	[CompilerGenerated]
	private WeaponShowRoomCameraManager FABFJJHNLDP__BackingField;

	public WeaponShowRoomObjManager AIGJMLJONFH
	{
		[CompilerGenerated]
		get
		{
			return KPABDDGKONH__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			KPABDDGKONH__BackingField = value;
		}
	}

	public WeaponShowRoomCameraManager EDOPBEOOPNE
	{
		[CompilerGenerated]
		get
		{
			return FABFJJHNLDP__BackingField;
		}
		[CompilerGenerated]
		private set
		{
			FABFJJHNLDP__BackingField = value;
		}
	}

	public override void Awake()
	{
		base.Awake();
		AIGJMLJONFH = new GameObject("[WeaponShowRoomManager]").AddComponent<WeaponShowRoomObjManager>();
		AIGJMLJONFH.transform.SetParent(transform, worldPositionStays: false);
		EDOPBEOOPNE = new GameObject("[WeaponShowRoomCameraManager]").AddComponent<WeaponShowRoomCameraManager>();
		EDOPBEOOPNE.transform.SetParent(transform, worldPositionStays: false);
	}
}
