using AVG3D.Common;
using AVG3DSystem;
using Cinemachine;
using UnityEngine;

public class KHJNGAFFMNI : MHBKGGJEDMD
{
	private AVG3DCommand_CameraLookAt HMFEKCENCBD;

	public string DHMDGHJLEGJ;

	public string IDCDGIOHPGO;

	public new bool PIPFPHLHFGG()
	{
		return true;
	}

	public override bool KOKDAPHLDLA(AVG3DEngine KABEFJGNOMD)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		if (/*Error near IL_0002: Stack underflow*/ > /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = /*Error near IL_0004: Stack underflow*/^ 5;
		/*Error near IL_0004: Not a type handle*/;
	}

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		base.IDELALHLBFE(KABEFJGNOMD);
		CinemachineVirtualCamera cinemachineVirtualCamera = KABEFJGNOMD.GGADMIEBMAC.DBENLBAGEDC();
		if (cinemachineVirtualCamera == null)
		{
			return;
		}
		GameObject gameObject = KABEFJGNOMD.IEMJPCPOJKP.JIPOHBMMHEL(DHMDGHJLEGJ);
		if (gameObject == null)
		{
			return;
		}
		Transform lookAt = null;
		Transform[] componentsInChildren = gameObject.GetComponentsInChildren<Transform>(includeInactive: true);
		foreach (Transform transform in componentsInChildren)
		{
			if (transform != gameObject.transform && transform.name == IDCDGIOHPGO)
			{
				lookAt = transform;
				break;
			}
		}
		cinemachineVirtualCamera.LookAt = lookAt;
	}

	public KHJNGAFFMNI(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			HMFEKCENCBD = KILDIENPFIK as AVG3DCommand_CameraLookAt;
			DHMDGHJLEGJ = HMFEKCENCBD.modelName;
			IDCDGIOHPGO = HMFEKCENCBD.nodeName;
		}
	}

	public override void HCNACLAIJAB(AVG3DEngine KABEFJGNOMD)
	{
	}

	public new void OIABGGFHNCL()
	{
	}
}
