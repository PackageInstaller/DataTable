using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class PropertyUICtrl : UIControllerBase
{
	[AutoBind(".", AutoBindAttribute.InitState.NotInit, false)]
	public CommonUIStateController muiStateCtrl;

	[AutoBind("./IconImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image mImgProp;

	[AutoBind("./NameText", AutoBindAttribute.InitState.NotInit, false)]
	public Text mNameText;

	[AutoBind("./ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text mValueText;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
	}

	public void Show(CommonPropertyInfo _1)
	{
		ConfigDataPropertiesInfo configDataPropertiesInfo = ConfigDataLoader.Instance.GetConfigDataPropertiesInfo((int)_1.Id);
		mNameText.text = ConfigDataUtils._0024kGb(configDataPropertiesInfo.NameStrKey);
		mValueText.text = "+" + CharacterUtil.GetPropertyValueById((int)_1.Id, _1.Value);
		UIUtility.SetCharacterPropImg(mImgProp, _1.Id);
	}
}
