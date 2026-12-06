using System.Runtime.CompilerServices;
using AVG3D.Common;
using AVG3DSystem;
using LogEngine;
using UnityEngine;

public class IKJGLPMNJGA : MHBKGGJEDMD
{
	[CompilerGenerated]
	private sealed class HCHBEKLKPHP
	{
		public float elapsedTime;

		public IKJGLPMNJGA _003C_003E4__this;

		public Transform target;

		public Vector3 startWorld;

		public AVG3DEngine engine;

		public int id;

		internal void JJBCKOIFLGH()
		{
			elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, _003C_003E4__this.NNGMBEAHCCB);
			target.position = DNJMPMJOCIO.LOFOLDDJJFB(startWorld, _003C_003E4__this.KILBMGCNDDH, _003C_003E4__this.LNDEAOAEBCE, elapsedTime);
			target.rotation = Quaternion.Euler(target.rotation.eulerAngles + _003C_003E4__this.DCJKBPCJHNE);
			if (elapsedTime >= _003C_003E4__this.NNGMBEAHCCB)
			{
				_003C_003E4__this.OFELCHAIOGD(engine, target, id);
			}
		}

		internal void NPIFLHCGGED()
		{
			if (target != null)
			{
				target.position = DNJMPMJOCIO.LOFOLDDJJFB(startWorld, _003C_003E4__this.KILBMGCNDDH, _003C_003E4__this.LNDEAOAEBCE, _003C_003E4__this.NNGMBEAHCCB);
			}
			_003C_003E4__this.OFELCHAIOGD(engine, target, id);
		}

		public HCHBEKLKPHP()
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

	private AVG3DCommand_ThrowItem AABMNDLGEHM;

	private string PJKJJMPGAJL;

	private Vector3 KILBMGCNDDH = Vector3.zero;

	private float FCAPDBEJEPO;

	private float GDMFAGOGOIF;

	private Vector3 DCJKBPCJHNE = Vector3.zero;

	private float NNGMBEAHCCB;

	private Vector3 LNDEAOAEBCE = Vector3.zero;

	internal override void IDELALHLBFE(AVG3DEngine KABEFJGNOMD)
	{
		HCHBEKLKPHP CS_0024_003C_003E8__locals40 = new HCHBEKLKPHP();
		CS_0024_003C_003E8__locals40._003C_003E4__this = this;
		CS_0024_003C_003E8__locals40.engine = KABEFJGNOMD;
		base.IDELALHLBFE(CS_0024_003C_003E8__locals40.engine);
		GameObject gameObject = CS_0024_003C_003E8__locals40.engine.BAECKMHJHKB.AHOLKABINKB.HNOGMECDACG(PJKJJMPGAJL);
		if (gameObject == null)
		{
			LoggerHelper.Error("[AVG3D-ThrowItemCommand] target == null !!");
			return;
		}
		CS_0024_003C_003E8__locals40.target = gameObject.transform;
		CS_0024_003C_003E8__locals40.startWorld = CS_0024_003C_003E8__locals40.target.transform.position;
		CS_0024_003C_003E8__locals40.elapsedTime = 0f;
		CS_0024_003C_003E8__locals40.id = 0;
		CS_0024_003C_003E8__locals40.id = CS_0024_003C_003E8__locals40.engine.BAECKMHJHKB.AHOLKABINKB.JAKEBIAHLDN(() =>
		{
			CS_0024_003C_003E8__locals40.elapsedTime = Mathf.Min(CS_0024_003C_003E8__locals40.elapsedTime + Time.deltaTime, CS_0024_003C_003E8__locals40._003C_003E4__this.NNGMBEAHCCB);
			CS_0024_003C_003E8__locals40.target.position = DNJMPMJOCIO.LOFOLDDJJFB(CS_0024_003C_003E8__locals40.startWorld, CS_0024_003C_003E8__locals40._003C_003E4__this.KILBMGCNDDH, CS_0024_003C_003E8__locals40._003C_003E4__this.LNDEAOAEBCE, CS_0024_003C_003E8__locals40.elapsedTime);
			CS_0024_003C_003E8__locals40.target.rotation = Quaternion.Euler(CS_0024_003C_003E8__locals40.target.rotation.eulerAngles + CS_0024_003C_003E8__locals40._003C_003E4__this.DCJKBPCJHNE);
			if (CS_0024_003C_003E8__locals40.elapsedTime >= CS_0024_003C_003E8__locals40._003C_003E4__this.NNGMBEAHCCB)
			{
				CS_0024_003C_003E8__locals40._003C_003E4__this.OFELCHAIOGD(CS_0024_003C_003E8__locals40.engine, CS_0024_003C_003E8__locals40.target, CS_0024_003C_003E8__locals40.id);
			}
		});
		CS_0024_003C_003E8__locals40.engine.BAECKMHJHKB.AHOLKABINKB.ALCGNHBGIJI(CS_0024_003C_003E8__locals40.target, () =>
		{
			if (CS_0024_003C_003E8__locals40.target != null)
			{
				CS_0024_003C_003E8__locals40.target.position = DNJMPMJOCIO.LOFOLDDJJFB(CS_0024_003C_003E8__locals40.startWorld, CS_0024_003C_003E8__locals40._003C_003E4__this.KILBMGCNDDH, CS_0024_003C_003E8__locals40._003C_003E4__this.LNDEAOAEBCE, CS_0024_003C_003E8__locals40._003C_003E4__this.NNGMBEAHCCB);
			}
			CS_0024_003C_003E8__locals40._003C_003E4__this.OFELCHAIOGD(CS_0024_003C_003E8__locals40.engine, CS_0024_003C_003E8__locals40.target, CS_0024_003C_003E8__locals40.id);
		});
	}

	public void OFELCHAIOGD(AVG3DEngine KABEFJGNOMD, Transform IEELGIJIDAL, int PCEIEBPKBEL)
	{
		KABEFJGNOMD?.BAECKMHJHKB?.AHOLKABINKB?.OECNENIDECO(PCEIEBPKBEL);
		KABEFJGNOMD?.BAECKMHJHKB?.AHOLKABINKB?.PELJOKFIPKN(IEELGIJIDAL);
	}

	public IKJGLPMNJGA(AVG3DCommandBase KILDIENPFIK)
		: base(KILDIENPFIK)
	{
		if (KILDIENPFIK != null)
		{
			AABMNDLGEHM = KILDIENPFIK as AVG3DCommand_ThrowItem;
			PJKJJMPGAJL = AABMNDLGEHM.itemId;
			KILBMGCNDDH = new Vector3(AABMNDLGEHM.initialVelocityX, AABMNDLGEHM.initialVelocityY, AABMNDLGEHM.initialVelocityZ);
			FCAPDBEJEPO = 0f - AABMNDLGEHM.gravity;
			GDMFAGOGOIF = AABMNDLGEHM.resistanceXZ;
			DCJKBPCJHNE = new Vector3(AABMNDLGEHM.rotationX, AABMNDLGEHM.rotationY, AABMNDLGEHM.rotationZ);
			NNGMBEAHCCB = AABMNDLGEHM.duration;
			LNDEAOAEBCE = new Vector3(GDMFAGOGOIF, FCAPDBEJEPO, GDMFAGOGOIF);
		}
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
}
