using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;
using CommonFrameWork;
using UnityEngine;

public class EFIBDAMDOMA : PFKKGPEDNLA
{
	[CompilerGenerated]
	private sealed class PDHMBLDGBAA
	{
		public Action callBack;

		public PDHMBLDGBAA()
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

		internal void GJIAEJPJLBE()
		{
			callBack?.Invoke();
		}
	}

	[CompilerGenerated]
	private bool HGGLNAAMBDI__BackingField;

	[CompilerGenerated]
	private KOALNCOOKKG NCFIOBAEEAD__BackingField;

	private Dictionary<GameObject, string> DGMLOJBNAKC = new Dictionary<GameObject, string>();

	public bool DDFOJMHHHLA
	{
		[CompilerGenerated]
		get
		{
			return HGGLNAAMBDI__BackingField;
		}
		[CompilerGenerated]
		set
		{
			HGGLNAAMBDI__BackingField = value;
		}
	}

	protected KOALNCOOKKG JKFOMDOOEEJ
	{
		[CompilerGenerated]
		get
		{
			return NCFIOBAEEAD__BackingField;
		}
		[CompilerGenerated]
		set
		{
			NCFIOBAEEAD__BackingField = value;
		}
	}

	public virtual void MHEEICBDOEE()
	{
		DGMLOJBNAKC.Clear();
	}

	public EFIBDAMDOMA(KOALNCOOKKG ELMFNGIGAFA)
	{
		JKFOMDOOEEJ = ELMFNGIGAFA;
		DDFOJMHHHLA = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(JKFOMDOOEEJ.OEGPPIBHOMI.ONFNKGIOIAH);
	}

	public virtual void OFIBOPNLAJI()
	{
		if (!(JKFOMDOOEEJ.GBNCDMBLKMC() == null) && !(MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()) == null))
		{
			MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()).OFIBOPNLAJI();
		}
	}

	protected void AAAGKALBIAL(Transform GIANBBJADPH, StringBuilder NLPHAFMBOPM)
	{
		NLPHAFMBOPM.Append(GIANBBJADPH.name);
		NLPHAFMBOPM.Append(GIANBBJADPH.childCount);
		for (int i = 0; i < GIANBBJADPH.childCount; i++)
		{
			AAAGKALBIAL(GIANBBJADPH.GetChild(i), NLPHAFMBOPM);
		}
	}

	protected string DBMBAHBENHL(GameObject BPNAMLNEDMJ)
	{
		StringBuilder stringBuilder = new StringBuilder();
		AAAGKALBIAL(BPNAMLNEDMJ.transform, stringBuilder);
		return stringBuilder.ToString().GetHashCode().ToString();
	}

	protected FurnitureEffectController MKLADOJOHCP(GameObject BPNAMLNEDMJ)
	{
		if (BPNAMLNEDMJ == null)
		{
			return null;
		}
		FurnitureEffectController furnitureEffectController = BPNAMLNEDMJ.GGIKAPJFCNL<FurnitureEffectController>();
		if (DGMLOJBNAKC.TryGetValue(BPNAMLNEDMJ, out var value))
		{
			string text = DBMBAHBENHL(BPNAMLNEDMJ);
			if (value != text)
			{
				furnitureEffectController.ELIBEAICKCL();
				DGMLOJBNAKC.set_Item(BPNAMLNEDMJ, text);
			}
		}
		else
		{
			string value2 = DBMBAHBENHL(BPNAMLNEDMJ);
			DGMLOJBNAKC.Add(BPNAMLNEDMJ, value2);
		}
		return furnitureEffectController;
	}

	public virtual void DDADKNNALBM()
	{
		DDFOJMHHHLA = Singleton<KCCEOAPFOEH>.Instance.ILKCDDJHNFD(JKFOMDOOEEJ.OEGPPIBHOMI.ONFNKGIOIAH);
		JFPJEABMNDP();
	}

	public virtual void LMLELCEIMCF(Action LBMGENDDBAI)
	{
		PDHMBLDGBAA CS_0024_003C_003E8__locals3 = new PDHMBLDGBAA();
		CS_0024_003C_003E8__locals3.callBack = LBMGENDDBAI;
		GameObject gameObject = JKFOMDOOEEJ.GBNCDMBLKMC();
		if ((object)gameObject != null)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
		FurnitureEffectController furnitureEffectController = MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC());
		if (furnitureEffectController == null)
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
			return;
		}
		furnitureEffectController.NFHMBEGNHLH();
		furnitureEffectController.CJPJABJNIAP(() =>
		{
			CS_0024_003C_003E8__locals3.callBack?.Invoke();
		});
	}

	public virtual void JFPJEABMNDP()
	{
		GameObject gameObject = JKFOMDOOEEJ.GBNCDMBLKMC();
		if ((object)gameObject != null)
		{
			gameObject.KJKHOEOBEPE(JLDANEKNAAH: true);
		}
	}

	public virtual GameObject EPDPNMADJHD()
	{
		/*Error: Read out of bounds.*/;
	}

	public virtual void NFHMBEGNHLH()
	{
		if (!(JKFOMDOOEEJ.GBNCDMBLKMC() == null) && !(MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()) == null))
		{
			MKLADOJOHCP(JKFOMDOOEEJ.GBNCDMBLKMC()).NFHMBEGNHLH();
		}
	}

	public virtual void DJKFBOHJDBP(GameObject BPNAMLNEDMJ)
	{
	}
}
