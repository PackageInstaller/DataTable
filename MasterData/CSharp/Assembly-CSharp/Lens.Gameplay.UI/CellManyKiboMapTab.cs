using System;
using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class CellManyKiboMapTab : UIModule
{
	protected const string MAP_NAME = "mapName";

	protected const string ON_CLICK = "onClick";

	protected const string TAG_ICON = "tagIcon";

	protected LTextMeshProUGUIBinderWrap<string> m_mapName;

	protected LButtonBinderWrap<UnityAction> m_onClick;

	protected LImageBinderWrap<string> m_tagIcon;

	protected const string BUTTON_ANIMATOR = "ButtonAnimator";

	protected const string MAP_NAME_COLOR = "mapNameColor";

	protected Animator m_buttonAnimator;

	protected LTextMeshProUGUI m_mapNameColor;

	private const string AnimSelectParam = "select";

	private ManyKiboMapTabData m_data;

	private Action<ManyKiboMapTabData> m_onClickAction;

	public override void BindComponent()
	{
		base.BindComponent();
		m_buttonAnimator = bind.GetComponent<Animator>("ButtonAnimator");
		m_mapNameColor = bind.GetComponent<LTextMeshProUGUI>("mapNameColor");
		m_mapName = new LTextMeshProUGUIBinderWrap<string>("mapName", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("onClick", bind);
		m_tagIcon = new LImageBinderWrap<string>("tagIcon", bind);
	}

	public override void Created()
	{
		m_onClick.Add = OnClick;
	}

	public void SetData(ManyKiboMapTabData data, Action<ManyKiboMapTabData> onClickAction)
	{
		m_data = data;
		m_onClickAction = onClickAction;
		m_mapName.Value = data.sceneName;
		m_tagIcon.Value = data.tagIcon;
		ColorUtility.TryParseHtmlString(data.nameOutline, out var color);
		color.a = 0.67f;
		m_mapNameColor.style.useOutline = true;
		m_mapNameColor.style.outlineColor = color;
		m_mapNameColor.RefreshStyle();
	}

	public ManyKiboMapTabData GetData()
	{
		return m_data;
	}

	public void SetSelect(bool isSelect)
	{
		m_buttonAnimator.SetBool("select", isSelect);
	}

	private void OnClick()
	{
		m_onClickAction?.Invoke(m_data);
	}
}
