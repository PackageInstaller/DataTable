using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Runtime.CompilerServices;
using Google.Protobuf.Collections;

internal abstract class MMEMDOGDKOB
{
	[CompilerGenerated]
	private LHKFBABNPMG JADPOIBIFAB__BackingField;

	[AKKEFECJKHH]
	protected Func<object[], object> IIPEOEDFAIK;

	[AKKEFECJKHH]
	protected Func<object[], object> LBCDGGGBKBB;

	public LHKFBABNPMG IACDBJHPKJD
	{
		[CompilerGenerated]
		get
		{
			return JADPOIBIFAB__BackingField;
		}
		[CompilerGenerated]
		protected set
		{
			JADPOIBIFAB__BackingField = value;
		}
	}

	internal abstract LHKFBABNPMG PKHEPLDHPBI();

	protected MMEMDOGDKOB()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xAA*/;
	}

	protected bool IEMPIGODEPI(object[] NLFIIMBODEI, Func<object[], object> GLOMABFJPLO, IBCGBHJGJNA.CDGFHJGMBCM.DANIDBDNDKB DCNCKLOKFJM)
	{
		NLFIIMBODEI[1] = (int)DCNCKLOKFJM;
		bool result = false;
		if (GLOMABFJPLO != null)
		{
			result = (bool)GLOMABFJPLO(NLFIIMBODEI);
		}
		return result;
	}

	internal virtual void JHDJLCKFCHP(string FJPEDDJOIPP, RepeatedField<string> KBIJFABNCNG, string ALILNIOFKKF, RepeatedField<string> BKHHKGFCEJJ, Type KCJIGNOBDBF)
	{
		string ePKAPFGDHLC = string.Format("(" + FJPEDDJOIPP + ")", CGGIPILPJON.FMIFCLOBCFF(KBIJFABNCNG)).Replace("T_", "c.T_");
		List<ParameterExpression> list = global::CBJBMMNFNCJ<List<ParameterExpression>>.BPNNBLKPKGL();
		list.Add(Expression.Parameter(KCJIGNOBDBF, "c"));
		CGGIPILPJON.NLEFMEJGHOJ(ePKAPFGDHLC, list, "FailCheckConditionLambda", out IIPEOEDFAIK);
		if (!string.IsNullOrEmpty(ALILNIOFKKF))
		{
			string ePKAPFGDHLC2 = string.Format("(" + ALILNIOFKKF + ")", CGGIPILPJON.FMIFCLOBCFF(BKHHKGFCEJJ)).Replace("C_", "c.C_");
			list.Clear();
			list.Add(Expression.Parameter(typeof(IBCGBHJGJNA.CDGFHJGMBCM.PLJELMFFMNC), "c"));
			list.Add(Expression.Parameter(typeof(int), "time"));
			CGGIPILPJON.NLEFMEJGHOJ(ePKAPFGDHLC2, list, "FailedConditionLambda", out LBCDGGGBKBB);
		}
		global::CBJBMMNFNCJ<List<ParameterExpression>>.ReleaseGlobal(list);
	}

	internal void IIIMPDJCLFC(IBCGBHJGJNA.CDGFHJGMBCM.DANIDBDNDKB JBCOHIOEBCN, object[] IHFLAMFHCNM, object[] APEELEKHMAE)
	{
		if (IIPEOEDFAIK != null && IEMPIGODEPI(APEELEKHMAE, LBCDGGGBKBB, JBCOHIOEBCN))
		{
			IACDBJHPKJD = (((bool)IIPEOEDFAIK(IHFLAMFHCNM)) ? PKHEPLDHPBI() : IACDBJHPKJD);
		}
	}
}
