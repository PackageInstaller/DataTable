using System.Collections.Generic;
using Azur.Gameplay.UI;
using UnityEngine;

namespace Gameplay.UI.Page.Map.BigMap.Module;

public class CellExploreTxt : UIModule
{
	private const string TXT = "txt";

	private const string LOCAL_ROT = "localRot";

	private const string LOCAL_POS = "localPos";

	private LTextMeshProUGUIBinderWrap<string> m_txt;

	private RectTransformBinderWrapVector3 m_localRot;

	private RectTransformBinderWrapVector3 m_localPos;

	private static readonly Dictionary<int, Vector3> s_txtPosMap = new Dictionary<int, Vector3>
	{
		[1] = new Vector3(-63.49f, -20.34f, 0f),
		[2] = new Vector3(-57.84f, -12.29f, 0f),
		[3] = new Vector3(-51.89f, -4.46f, 0f),
		[4] = new Vector3(-43.71f, 2.33f, 0f),
		[5] = new Vector3(-34.85f, 3f, 0f),
		[6] = new Vector3(-29.95f, 10.04f, 0f),
		[7] = new Vector3(-20.29f, 13.67f, 0f),
		[8] = new Vector3(-11.94f, 11.71f, 0f),
		[9] = new Vector3(-4.89f, 16.92f, 0f),
		[10] = new Vector3(5.36f, 16.92f, 0f)
	};

	private static readonly Dictionary<int, Vector3> s_txtRotMap = new Dictionary<int, Vector3>
	{
		[1] = new Vector3(0f, 0f, 56f),
		[2] = new Vector3(0f, 0f, 52f),
		[3] = new Vector3(0f, 0f, 44f),
		[4] = new Vector3(0f, 0f, 40f),
		[5] = new Vector3(0f, 0f, 40f),
		[6] = new Vector3(0f, 0f, 28f),
		[7] = new Vector3(0f, 0f, 22f),
		[8] = new Vector3(0f, 0f, 22f),
		[9] = new Vector3(0f, 0f, 0f),
		[10] = new Vector3(0f, 0f, 0f)
	};

	public override void BindComponent()
	{
		base.BindComponent();
		m_txt = new LTextMeshProUGUIBinderWrap<string>("txt", bind);
		m_localRot = new RectTransformBinderWrapVector3("localRot", bind);
		m_localPos = new RectTransformBinderWrapVector3("localPos", bind);
	}

	public override void Created()
	{
	}

	public void SetDataContent(ExploreTxtCellData data, int index = -1)
	{
		if (data == null)
		{
			data = new ExploreTxtCellData();
		}
		m_txt.Value = data.txt ?? string.Empty;
		m_localPos.Value = (s_txtPosMap.TryGetValue(data.index, out var value) ? value : Vector3.zero);
		m_localRot.Value = (s_txtRotMap.TryGetValue(data.index, out var value2) ? value2 : Vector3.zero);
	}

	public void setDataContent(ExploreTxtCellData data, int index = -1)
	{
		SetDataContent(data, index);
	}
}
