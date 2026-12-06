using CommonFrameWork;
using UnityEngine;

public class CafeScheduleIconSetting : MonoBehaviour
{
	private void Start()
	{
		uint num = Singleton<ELCLECKEIGP>.Instance.IMGHNIFGJKD;
		PCODPEIDJAH dataById = LKPKEOCIFAI.PEDBKAPFHAB.GetDataById(num);
		if (dataById != null)
		{
			Sprite sprite = Singleton<JIHMNDGPNMF>.Instance.DJPIJMGCPPB("Icon/Avatar/Avatar_Half_" + dataById.CLPIBAHMDDP);
			GetComponent<MeshRenderer>().sharedMaterial.SetTexture("_BaseMap", sprite.texture);
		}
	}

	public CafeScheduleIconSetting()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		((short[])/*Error near IL_0003: Stack underflow*/)[/*Error near IL_0003: Stack underflow*/] = (short)/*Error near IL_0003: Stack underflow*/;
		if (/*Error near IL_0005: Stack underflow*/ < /*Error near IL_0005: Stack underflow*/)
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
