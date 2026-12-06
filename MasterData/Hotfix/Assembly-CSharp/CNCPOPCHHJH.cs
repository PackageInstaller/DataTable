using System.Collections.Generic;
using UnityEngine;

public class CNCPOPCHHJH : ADGOOKJEIPP
{
	public GPDCPOHFKPD KKJNOCOJFFI;

	private static Dictionary<string, float> LKGBENPOEBA = new Dictionary<string, float>();

	protected override Vector3 AGKFMNDFFLG()
	{
		if (KKJNOCOJFFI == null)
		{
			return base.AGKFMNDFFLG();
		}
		if (KKJNOCOJFFI.CJGMPBIJDOL == BMBAMAFMGMP.Path || KKJNOCOJFFI.CJGMPBIJDOL == BMBAMAFMGMP.IdleAnim)
		{
			if (KKJNOCOJFFI.EBCMAMLOPAA != null && KKJNOCOJFFI.EBCMAMLOPAA.AJFLKOIGGHO != 0)
			{
				IBIGFIFJAPA dataById = LKPKEOCIFAI.MHPLMLMJACA.GetDataById(KKJNOCOJFFI.EBCMAMLOPAA.AJFLKOIGGHO);
				if (dataById != null)
				{
					return new Vector3(0f, (float)dataById.GJBPAKJLCCG, 0f);
				}
			}
		}
		else
		{
			string text = KKJNOCOJFFI.JCJBLFPGGHA();
			if (MFOJJCADFLK.FNGCCMMKDEK(text))
			{
				return base.AGKFMNDFFLG();
			}
			foreach (KeyValuePair<string, float> item in LKGBENPOEBA)
			{
				if (text.Contains(item.Key))
				{
					return new Vector3(0f, item.Value, 0f);
				}
			}
		}
		return base.AGKFMNDFFLG();
	}

	protected override Vector3 HMCBEKENMNA(Vector3 AEIKEGNHHAG)
	{
		if (KKJNOCOJFFI == null)
		{
			return base.HMCBEKENMNA(AEIKEGNHHAG);
		}
		Transform transform = KKJNOCOJFFI.MFACLPCMNHE();
		if (transform != null)
		{
			Vector3 position = transform.position;
			return new Vector3(position.x - AEIKEGNHHAG.x, 0f, position.z - AEIKEGNHHAG.z);
		}
		return base.HMCBEKENMNA(AEIKEGNHHAG);
	}

	public CNCPOPCHHJH()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Unknown opcode: 0xCE*/;
	}

	public virtual void LPGHBBNLIFA(GPDCPOHFKPD KKJNOCOJFFI)
	{
		this.KKJNOCOJFFI = KKJNOCOJFFI;
		LKPKEOCIFAI.MHPLMLMJACA.ForcePreLoadAll();
		foreach (IBIGFIFJAPA item in LKPKEOCIFAI.MHPLMLMJACA.GetList())
		{
			if (!MFOJJCADFLK.FNGCCMMKDEK(item.MMCAOPFJBFF))
			{
				LKGBENPOEBA.set_Item(item.MMCAOPFJBFF, (float)item.GJBPAKJLCCG);
			}
		}
	}
}
