using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;

namespace Azur.Gameplay.Graph.BevTree;

[Name("随机劳作奇波休息技能", 0)]
[Description("随机劳作奇波休息技能,game表,HOME_PET_REST_SKILL")]
public class HomeRandomRestSkill : HomeOneBaseAction
{
	[Name("目标技能ID", 0)]
	[BlackboardOnly]
	public BBParameter<int> restSkillId;

	[BlackboardOnly]
	public BBParameter<int> petConfId;

	public bool isPetRun;

	protected override string info => "[随机休息技能ID] ";

	protected override bool OnPlay()
	{
		TDPetHomeTalent data = TDBaseTable<TDPetHomeTalentTable, TDPetHomeTalent, int>.GetData(petConfId.value);
		int num = 0;
		num = ((!isPetRun) ? data.homePetRestSkill.RandomElement() : data.homePetRunSkill.RandomElement());
		restSkillId.SetValue(num);
		return true;
	}
}
