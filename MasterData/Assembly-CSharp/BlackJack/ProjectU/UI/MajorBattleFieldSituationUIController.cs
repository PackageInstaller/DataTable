using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public sealed class MajorBattleFieldSituationUIController : UIControllerBase
{
	private Image m_icon;

	[AutoBind("./IconGroup/TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_name;

	[AutoBind("./InfoGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public UnderscoreLinkText m_desc;

	[AutoBind("./IconGroup/ItemDummy", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_iconDummy;

	public void Refresh(ConfigDataMajorBattleFieldGridEffectInfo p1)
	{
		m_name.SetTextSafely(string.IsNullOrEmpty(p1.NameStrKey) ? string.Empty : ConfigDataUtils._0024Shb(p1.NameStrKey));
		m_desc.SetContentText(string.IsNullOrEmpty(p1.DescStrKey) ? string.Empty : ConfigDataUtils._0024Shb(p1.DescStrKey));
		m_icon.SetSpriteSafely(p1.Icon);
		m_icon.gameObject.SetActiveSafely(!string.IsNullOrEmpty(p1.Icon));
	}

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_desc.SetContentAutoData(new LinkClickAutoShowData(p1: false));
		m_icon = m_iconDummy.GetComponent<Image>();
		if (m_icon == null)
		{
			m_icon = m_iconDummy.gameObject.AddComponent<Image>();
		}
		m_icon.raycastTarget = false;
	}
}
