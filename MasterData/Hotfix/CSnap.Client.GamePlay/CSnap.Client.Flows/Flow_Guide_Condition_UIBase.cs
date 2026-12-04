using ParadoxNotion.Design;

namespace CSnap.Client.Flows;

[Color("4a86e8")]
public class Flow_Guide_Condition_UIBase : Flow_Guide_Condition_Base
{
	[Header("UI界面名称")]
	[GuideNodeField(E_GuideNodeFieldType.UI_NAME, "UI界面名称")]
	public string UIName;
}
