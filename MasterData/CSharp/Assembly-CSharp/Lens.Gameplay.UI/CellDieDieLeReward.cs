using System.Collections.Generic;
using Azur.Gameplay;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;

namespace Lens.Gameplay.UI;

[CSPage("CellDieDieLeReward")]
public class CellDieDieLeReward : UIModule
{
	private const string IMG_ICON = "img_icon";

	private const string TXT_DESC = "txt_desc";

	private const string ACTIVE_IS_CHECK = "active_isCheck";

	private LImageBinderWrap<string> m_imgIcon;

	private LTextMeshProUGUIBinderWrap<string> m_txtDesc;

	private GameObjectBinderWrapBool m_activeIsCheck;

	private static Dictionary<int, string> m_rewardsConf = new Dictionary<int, string>
	{
		{ 1, "puzzle_jenga_{0}_Introduction_wood" },
		{ 2, "puzzle_jenga_{0}_Introduction_metal" },
		{ 3, "puzzle_jenga_{0}_Introduction_gold" }
	};

	private const string REWARD_ICON_FORMAT = "UI/Atlas/DieDieLe/tex_totemjenga_icon_0{0}";

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIcon = new LImageBinderWrap<string>("img_icon", bind);
		m_txtDesc = new LTextMeshProUGUIBinderWrap<string>("txt_desc", bind);
		m_activeIsCheck = new GameObjectBinderWrapBool("active_isCheck", bind);
	}

	public override void Created()
	{
	}

	public void ShowReward(int rewardId, bool isDone, bool activeIsCheck)
	{
		m_imgIcon.Value = $"UI/Atlas/DieDieLe/tex_totemjenga_icon_0{rewardId.ToString()}";
		m_txtDesc.Value = TDWordsTable.GetValue(string.Format(m_rewardsConf.get_Item(rewardId), activeIsCheck ? "active" : "common"));
		m_activeIsCheck.Value = isDone;
	}
}
