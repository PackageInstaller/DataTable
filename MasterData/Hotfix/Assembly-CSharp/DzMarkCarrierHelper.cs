using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class DzMarkCarrierHelper : DzEdgeBaseUI
{
	private POJIACKEABB MELHPOJABAE;

	private bool DMFGPGKKJKC;

	private RectTransform IPNIAACLFGP;

	private RectTransform IKBOIFMKBJM;

	private RectTransform OMHGOAGHELG;

	private RectTransform FJKHHNCABOD;

	private Text NMKAEOOJCOO;

	protected override void IBOILHENDFI(bool APILLHCGNJF)
	{
		IPNIAACLFGP.gameObject.SetActive(APILLHCGNJF);
	}

	public void PIHKNKOGBBH(BDMBBEEBBJP JENCAPAELCK, POJIACKEABB MELHPOJABAE)
	{
		this.MELHPOJABAE = MELHPOJABAE;
		PJFNFLFBFJI(JENCAPAELCK);
		IPNFKGMIGKJ();
		MFDLJNIBBBH();
	}

	public override void PJFNFLFBFJI(BDMBBEEBBJP JENCAPAELCK)
	{
		IPNFKGMIGKJ();
		MFDLJNIBBBH();
	}

	private void MFDLJNIBBBH()
	{
		if (PLJIMODMACH.EOOGFICNNAN == CCPAMCMKACC.Car)
		{
			DMFGPGKKJKC = (PLJIMODMACH.JJBHJHOIKJJ.JLEPJJLANJG & 1) > 0;
		}
		OMHGOAGHELG.gameObject.SetActive(DMFGPGKKJKC);
		FJKHHNCABOD.gameObject.SetActive(!DMFGPGKKJKC);
		IKBOIFMKBJM.gameObject.SetActive(!DMFGPGKKJKC);
	}

	private float DENINNKOOBJ(float PFCFHCMPJDB, float GPBFIIBJOOK, float PNBPKKLHCFL)
	{
		//IL_0003: Invalid comparison between Unknown and F8
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_0009: Invalid comparison between Unknown and I4
		if (/*Error near IL_0002: Stack underflow*/ <= /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((double)/*Error near IL_0005: Stack underflow*/ > (double)/*Error near IL_0003: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0008: Stack underflow*/ <= /*Error near IL_0006: Stack underflow*/<< (int)/*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_000b: Stack underflow*/ <= (int)/*Error near IL_0009: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 6;
		/*Error: End of method reached without returning.*/;
	}

	private void IPNFKGMIGKJ()
	{
		LuaBindingNew component = gameObject.GetComponent<LuaBindingNew>();
		IPNIAACLFGP = component.BOPCJOMIGAC("mTran_DirArrow") as RectTransform;
		IKBOIFMKBJM = component.BOPCJOMIGAC("mTran_Tips") as RectTransform;
		OMHGOAGHELG = component.BOPCJOMIGAC("mTran_ShadowGreen") as RectTransform;
		FJKHHNCABOD = component.BOPCJOMIGAC("mTran_ShadowRed") as RectTransform;
		NMKAEOOJCOO = component.BOPCJOMIGAC("mText_Countdown") as Text;
		IPNIAACLFGP.gameObject.SetActive(INLOMAPDNAH);
	}

	private void LateUpdate()
	{
		if (MELHPOJABAE != null)
		{
			NMKAEOOJCOO.text = string.Format(HOMJKCMHFCE.OEFJKLGKDEC(903562), MELHPOJABAE.BBEMADFJCNO.MOKLNBFLMFP());
		}
	}

	protected override void IEHFGCONEJO(float PFOFDJHFBLE)
	{
		IPNIAACLFGP.localEulerAngles = new Vector3(0f, 0f, PFOFDJHFBLE);
	}

	protected override bool JLMBBOHMKON()
	{
		Vector3 position = PLJIMODMACH.COAJIAIFHLN.EHHBOIHKAOJ;
		Vector3 vector = DMAIBPDOCDD.CNEGNMJOJDI.IDIFDAKBCOE.WorldToScreenPoint(position);
		Vector2 vector2 = new Vector2(vector.x - ACEDCBDGEDK.x, vector.y - ACEDCBDGEDK.y);
		float num = DENINNKOOBJ(PFCFHCMPJDB, GPBFIIBJOOK, vector2.x);
		return vector2.y * vector2.y > num;
	}

	public DzMarkCarrierHelper()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		if ((int)/*Error near IL_0004: Stack underflow*/ == 0)
		{
			/*Error: Invalid branch target*/;
		}
		if (/*Error near IL_0006: Stack underflow*/ > /*Error near IL_0006: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		_ = 4;
		/*Error: End of method reached without returning.*/;
	}

	protected override void FAMCGCDDACA()
	{
		base.FAMCGCDDACA();
		transform.localScale = ((DMFGPGKKJKC && !INLOMAPDNAH) ? Vector3.zero : Vector3.one);
		if (INLOMAPDNAH)
		{
			Vector3 position = PLJIMODMACH.COAJIAIFHLN.EHHBOIHKAOJ;
			Vector3 vector = DMAIBPDOCDD.CNEGNMJOJDI.IDIFDAKBCOE.WorldToScreenPoint(position);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(AGFOOEIJDHF.parent as RectTransform, vector, NPDMJDHNAMK, out var localPoint);
			AGFOOEIJDHF.anchoredPosition = localPoint;
		}
	}
}
