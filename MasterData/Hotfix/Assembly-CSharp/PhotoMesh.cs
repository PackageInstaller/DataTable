using System;
using System.Runtime.CompilerServices;
using CommonFrameWork;
using UnityEngine;

public class PhotoMesh : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class ANFPFFBMDBA
	{
		public PhotoMesh _003C_003E4__this;

		public Vector3 center;

		public Vector3 vector3;

		internal void FIGGPKOODDI(string path, object obj, object data)
		{
			if (obj is GameObject loopEffect)
			{
				_003C_003E4__this.LoopEffect = loopEffect;
				_003C_003E4__this.LoopEffect.transform.localPosition = center + new Vector3(0f, 0f, vector3.z / 2f + 0.01f);
				_003C_003E4__this.LoopEffect.transform.localScale = vector3;
				_003C_003E4__this.LoopEffect.KJKHOEOBEPE(_003C_003E4__this.BNGFCOCOOMJ);
			}
		}

		internal void CAOCKDMMDNA(string path, object obj, object data)
		{
			if (obj is GameObject changeEffect)
			{
				_003C_003E4__this.ChangeEffect = changeEffect;
				_003C_003E4__this.ChangeEffect.transform.localPosition = center + new Vector3(0f, 0f, vector3.z / 2f + 0.01f);
				_003C_003E4__this.ChangeEffect.transform.localScale = vector3;
				_003C_003E4__this.ChangeEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		}

		public ANFPFFBMDBA()
		{
			//IL_0003: Invalid comparison between Unknown and I
			if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			if ((nint)/*Error near IL_0005: Stack underflow*/ < checked((nint)/*Error near IL_0003: Stack underflow*/))
			{
				/*Error: Invalid branch target*/;
			}
			if (/*Error near IL_0007: Stack underflow*/ != /*Error near IL_0007: Stack underflow*/)
			{
				/*Error: Invalid branch target*/;
			}
			/*Error: End of method reached without returning.*/;
		}
	}

	public bool IsHorizontal;

	[HideInInspector]
	public MeshRenderer MeshRenderer;

	private string EHLCEINOMFN = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene/Lobby_Corridor_PhotoWall_Loop.prefab";

	private string OKLEPABNHIL = "Assets/ArtsResource/Effect/Effect_sum/Aimo_Lobby/Lobby_scene/Lobby_Corridor_PhotoWall_once.prefab";

	[HideInInspector]
	public GameObject LoopEffect;

	[HideInInspector]
	public GameObject ChangeEffect;

	private bool BNGFCOCOOMJ = true;

	public void GFBALBNDODN()
	{
		BNGFCOCOOMJ = false;
	}

	private void OnDestroy()
	{
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(LoopEffect);
		Singleton<AHLDGDCHIPA>.Instance.GCCMABMJBBD(ChangeEffect);
	}

	private void Awake()
	{
		ANFPFFBMDBA CS_0024_003C_003E8__locals18 = new ANFPFFBMDBA();
		CS_0024_003C_003E8__locals18._003C_003E4__this = this;
		MeshRenderer = GetComponent<MeshRenderer>();
		Bounds bounds = MeshRenderer.bounds;
		CS_0024_003C_003E8__locals18.vector3 = bounds.size;
		CS_0024_003C_003E8__locals18.center = bounds.center;
		BKMCCJOHOHP(EHLCEINOMFN, (string path, object obj, object data) =>
		{
			if (obj is GameObject loopEffect)
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.LoopEffect = loopEffect;
				CS_0024_003C_003E8__locals18._003C_003E4__this.LoopEffect.transform.localPosition = CS_0024_003C_003E8__locals18.center + new Vector3(0f, 0f, CS_0024_003C_003E8__locals18.vector3.z / 2f + 0.01f);
				CS_0024_003C_003E8__locals18._003C_003E4__this.LoopEffect.transform.localScale = CS_0024_003C_003E8__locals18.vector3;
				CS_0024_003C_003E8__locals18._003C_003E4__this.LoopEffect.KJKHOEOBEPE(CS_0024_003C_003E8__locals18._003C_003E4__this.BNGFCOCOOMJ);
			}
		});
		BKMCCJOHOHP(OKLEPABNHIL, (string path, object obj, object data) =>
		{
			if (obj is GameObject changeEffect)
			{
				CS_0024_003C_003E8__locals18._003C_003E4__this.ChangeEffect = changeEffect;
				CS_0024_003C_003E8__locals18._003C_003E4__this.ChangeEffect.transform.localPosition = CS_0024_003C_003E8__locals18.center + new Vector3(0f, 0f, CS_0024_003C_003E8__locals18.vector3.z / 2f + 0.01f);
				CS_0024_003C_003E8__locals18._003C_003E4__this.ChangeEffect.transform.localScale = CS_0024_003C_003E8__locals18.vector3;
				CS_0024_003C_003E8__locals18._003C_003E4__this.ChangeEffect.KJKHOEOBEPE(JLDANEKNAAH: false);
			}
		});
	}

	private void BKMCCJOHOHP(string LABAOOBCNKB, Action<string, object, object> JJKNCOLEFOO)
	{
		Singleton<AHLDGDCHIPA>.Instance.IJKAHFLAHLG(LABAOOBCNKB, JJKNCOLEFOO, null, transform);
	}
}
