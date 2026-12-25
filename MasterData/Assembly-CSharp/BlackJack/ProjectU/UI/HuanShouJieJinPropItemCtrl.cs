using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using FixMath.NET;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class HuanShouJieJinPropItemCtrl : UIControllerBase
{
	private PropertiesId m_propId;

	private Fix64 m_val;

	[AutoBind("./TitleGroup/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_text;

	[AutoBind("./InfoGroup/IconGroup/IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_iconImage;

	[AutoBind("./InfoGroup/IconGroup/NumText", AutoBindAttribute.InitState.NotInit, false)]
	private Text m_numText;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_numText1;

	[AutoBind("./InfoGroup/IconGroup/NumText1", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController m_numCtrl;

	public void ShowProp(PropertiesId p1, Fix64 p2)
	{
		m_propId = p1;
		m_val = p2;
		ShowInternal();
	}

	public void ShowAddAni()
	{
		m_numCtrl.SetToUIStateExtra("Show");
	}

	private void ShowInternal()
	{
		ConfigDataLoader.Instance.GetConfigDataActorSignRestrainedMultInfo((int)m_propId);
		string propertyValueById = CharacterUtil.GetPropertyValueById((int)m_propId, (int)(long)m_val);
		m_numText.text = propertyValueById;
		m_numCtrl.SetToUIStateExtra("None");
	}
}
