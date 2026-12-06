using System.Collections.Generic;
using CommonFrameWork;
using UI.UIGizmos.uHyperTextExtensions;
using UnityEngine;
using UnityEngine.UI;
using XLua.LuaUiBind;

public class PCHAEEBLKHC
{
	private ScrollListChild PFBKHEFONBB;

	public void FJCKNDEFDKB(uint DONIJOKCEHD, uint JJDBINEHHEK)
	{
		AGAKLCLLJEN.FPNPPHIPMGF(PFBKHEFONBB, ECACABAAFDJ: true);
		PFBKHEFONBB.PNIJEOPHBEE();
		Transform transform = PFBKHEFONBB.JBJILGPFMHJ().GetComponent<LuaBindingNew>().GMBACJEEACH<Transform>("mTrans_GrpAttribute");
		transform.KJKHOEOBEPE(JLDANEKNAAH: false);
		Transform parent = transform.parent;
		parent.IDHJKFFKNME(JLDANEKNAAH: false);
		KNILHBPDLDO kNILHBPDLDO = Singleton<LIKELBFEHGG>.Instance.OINCPNPMFED(DONIJOKCEHD);
		int num = 0;
		foreach (KeyValuePair<uint, NKIPIDONODB> item in kNILHBPDLDO.DIMJNKMKLIN)
		{
			LuaBindingNew component = ((parent.childCount <= num) ? Object.Instantiate(transform, parent) : parent.GetChild(num)).GetComponent<LuaBindingNew>();
			component.KJKHOEOBEPE(JLDANEKNAAH: true);
			bool jLDANEKNAAH = item.Key == JJDBINEHHEK;
			component.GMBACJEEACH<Transform>("mTrans_ImgNow").KJKHOEOBEPE(jLDANEKNAAH);
			component.GMBACJEEACH<Transform>("mTrans_GrpNow").KJKHOEOBEPE(jLDANEKNAAH);
			component.GMBACJEEACH<UIRichText>("mText_Describe").text = item.Value.BFMLOLHOLPC.EFBNCCHMFCE;
			string text = LKPKEOCIFAI.GJBEGBIIAGH.GetDataById(55L).NHIJNFCHPLL.EFBNCCHMFCE;
			component.GMBACJEEACH<Text>("mText_Level").text = text + item.Key;
			num++;
		}
		transform.GetComponentInParent<ScrollRect>().JICNEMENKGI((int)(JJDBINEHHEK - 1));
	}

	public PCHAEEBLKHC(ScrollListChild PFBKHEFONBB)
	{
		this.PFBKHEFONBB = PFBKHEFONBB;
	}

	public void GCOIBHGFMOC()
	{
		ENGADFKMDHK();
	}

	public void ENGADFKMDHK()
	{
		AGAKLCLLJEN.FPNPPHIPMGF(PFBKHEFONBB, ECACABAAFDJ: false);
		PFBKHEFONBB.PNIJEOPHBEE();
	}
}
