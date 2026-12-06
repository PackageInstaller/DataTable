using System;
using System.Collections.Generic;
using System.Xml;
using UnityEngine;

public class LTEDefaultSpecialTargetTagChange : LTESpecialTargetTagChange
{
	public static Dictionary<IFFCNBNDFLM, Type> s_DicSubType;

	protected override IFFCNBNDFLM OKFIDNJMIKI
	{
		get
		{
			/*Error: Stack underflow*/;
			_ = 8;
			/*Error: End of method reached without returning.*/;
		}
	}

	protected override void OIGKDPHKIDK(XmlElement JJFCCPGGFEN)
	{
	}

	public override void FAGHHFMMNLH(XmlElement DMLAAAJAFLL, BKMHGHJGIKD OEOMIOFHMKD)
	{
		if (int.Parse(DMLAAAJAFLL.GetAttribute("type")) == 25 && DMLAAAJAFLL.HasAttribute("sub_type"))
		{
			IFFCNBNDFLM key = (IFFCNBNDFLM)Enum.Parse(typeof(IFFCNBNDFLM), DMLAAAJAFLL.GetAttribute("sub_type"));
			Type componentType = s_DicSubType.get_Item(key);
			((LTESpecialTargetTagChange)gameObject.AddComponent(componentType)).FAGHHFMMNLH(DMLAAAJAFLL, OEOMIOFHMKD);
			UnityEngine.Object.DestroyImmediate(this);
		}
	}

	public LTEDefaultSpecialTargetTagChange()
	{
		if (/*Error near IL_0002: Stack underflow*/ != /*Error near IL_0002: Stack underflow*/)
		{
			/*Error: Invalid branch target*/;
		}
		/*Error near IL_0002: Not a type handle*/;
	}

	static LTEDefaultSpecialTargetTagChange()
	{
		s_DicSubType = new Dictionary<IFFCNBNDFLM, Type>();
		s_DicSubType.Add(IFFCNBNDFLM.StrongHold, typeof(LTEGridsGroupSpecialTargetTagChange));
		s_DicSubType.Add(IFFCNBNDFLM.NPCEnemy, typeof(LTENPCEnemyGroupSpecialTargetTagChange));
	}

	protected override bool NPBGGGLFFCP(XmlDocument JLAKIDBEJPC, XmlElement JJFCCPGGFEN)
	{
		Debug.LogError("存在LTEDefaultSpecialTargetTagChange没有删除");
		return false;
	}

	protected override string JHKKNKAGODL()
	{
		Debug.LogError("存在LTEDefaultSpecialTargetTagChange没有删除");
		return "";
	}
}
