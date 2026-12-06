using UnityEngine;

public class PJHNIGDLFMA : MCKDKOLAOEB.ANINKHPPHEN
{
	private Vector2 OKJALJHLMDA = Vector2.zero;

	public override void LJBAPOOLLCD()
	{
		GUILayout.BeginHorizontal();
		GUI.contentColor = Color.white;
		GUILayout.Label(IBBCCIFKNNG("DrawCall") + " " + IBBCCIFKNNG("Information"), GUILayout.Height(20f));
		GUILayout.EndHorizontal();
		OKJALJHLMDA = GUILayout.BeginScrollView(OKJALJHLMDA, "Box");
		if (PGKNDEDDHGL())
		{
			GUILayout.Label("绘制信息只在编辑器模式下可见！");
		}
		else
		{
			GUILayout.Label("DrawCall can only be displayed in Editor Mode!");
		}
		GUILayout.EndScrollView();
	}

	public override DCLOFOAMGCK NMPNBBMHDNH()
	{
		/*Error: Method body consists only of 'ret', but nothing is being returned. Decompiled assembly might be a reference assembly.*/;
	}

	public PJHNIGDLFMA(MCKDKOLAOEB NAKDHOEPBKA)
		: base(NAKDHOEPBKA)
	{
	}
}
