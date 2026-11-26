using System;
using Azur.Gameplay.UI;
using UnityEngine.Events;

namespace Lens.Gameplay.UI;

public class TestAnimatorCell : UIModule
{
	private const string TXT_TITLE = "txt_name";

	private const string ONCLICK = "Onclick";

	private LTextMeshProUGUIBinderWrap<string> m_txtTitle;

	private LButtonBinderWrap<UnityAction> m_onClick;

	private string m_animName;

	private Action<string> m_onPlayAnim;

	public override void BindComponent()
	{
		base.BindComponent();
		m_txtTitle = new LTextMeshProUGUIBinderWrap<string>("txt_name", bind);
		m_onClick = new LButtonBinderWrap<UnityAction>("Onclick", bind);
	}

	public override void Created()
	{
	}

	public void SetData(string animName, Action<string> onPlayAnim)
	{
		m_animName = animName;
		m_onPlayAnim = onPlayAnim;
		m_txtTitle.Value = animName ?? string.Empty;
		m_onClick.Add = OnClickPlay;
	}

	private void OnClickPlay()
	{
		if (!string.IsNullOrEmpty(m_animName))
		{
			m_onPlayAnim?.Invoke(m_animName);
		}
	}
}
