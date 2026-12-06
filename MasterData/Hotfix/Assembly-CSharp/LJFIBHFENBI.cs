using System.Collections.Generic;
using Google.Protobuf.Collections;

public class LJFIBHFENBI : EGDFHCLGNNK
{
	public PGIDJFMDDPH.IBFLKBGCOKM.NGBCHKKAIEI BLMKHCDIEKN;

	public KIGIFPPMDJM LCJGEJKPIFD;

	public DDFBCBCFPEC EHOCJDMHENJ;

	public uint CBLHHMLLKCE;

	public bool HMMGGHBHHGC;

	public string EEAABNAGLBH => EHOCJDMHENJ.LOFOELMBDBM.EFBNCCHMFCE;

	public uint FHCEFEBIHKC => EHOCJDMHENJ.PMIAPCHHLIP;

	public override void NIJCKENBIHJ()
	{
	}

	public int GFOLFAAKPLD()
	{
		if (EHOCJDMHENJ == null)
		{
			return 0;
		}
		MapField<uint, uint> mapField = EHOCJDMHENJ.HFDKGJBDNOF;
		if (mapField == null || mapField.Count <= 0)
		{
			return 0;
		}
		foreach (KeyValuePair<uint, uint> item in mapField)
		{
			IEHDDBHDLBK dataById = LKPKEOCIFAI.AFBKJJKJIGM.GetDataById(item.Key, ignoreEmpty: true);
			if (dataById == null)
			{
				continue;
			}
			MapField<int, int> mapField2 = dataById.IDOLEIOFMPI;
			if (mapField2 == null)
			{
				continue;
			}
			using IEnumerator<KeyValuePair<int, int>> enumerator2 = mapField2.GetEnumerator();
			if (enumerator2.MoveNext())
			{
				return enumerator2.Current.Key;
			}
		}
		return 0;
	}

	public override void GGMBBFPLMHH()
	{
	}
}
