using System;
using UnityEngine;

namespace DarKov.UI;

[Serializable]
public class InputKeyToken
{
	public EDBCJCMPAHC type;

	public string text = "";

	public Sprite icon;

	public KeyCode keyCode;

	public int hintId;

	public bool clickable;

	private string EditorLabel => type switch
	{
		EDBCJCMPAHC.Key => "按键   [" + text + "]" + ((keyCode != KeyCode.None) ? ("   ⌨" + keyCode) : ""), 
		EDBCJCMPAHC.Icon => "图标   " + ((icon != null) ? icon.name : "(未指定)"), 
		EDBCJCMPAHC.Separator => "分隔符   " + text, 
		EDBCJCMPAHC.I18n => "本地化   " + MDMJBECKKOC(), 
		_ => type.ToString(), 
	};

	private string MDMJBECKKOC()
	{
		if (hintId <= 0)
		{
			return text;
		}
		LJKAONNAMOB lJKAONNAMOB = LKPKEOCIFAI.FJHELPGOLFH(hintId);
		if (lJKAONNAMOB == null)
		{
			return "(Hint表无 hintId " + hintId + ")";
		}
		return JPKBLHJDOAI.MEKONCAOKFG(lJKAONNAMOB.EIMFKKINHMG);
	}
}
