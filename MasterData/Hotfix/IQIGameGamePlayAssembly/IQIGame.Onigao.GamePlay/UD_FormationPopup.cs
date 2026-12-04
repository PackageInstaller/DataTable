using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_FormationPopup : UIBaseData
{
	public int formId;

	public int formPos;

	public int selectHeroCid;

	public static UD_FormationPopup Create(int formId, int formPos, int selectHeroCid)
	{
		UD_FormationPopup uD_FormationPopup = ClassPool<UD_FormationPopup>.Get();
		uD_FormationPopup.formId = formId;
		uD_FormationPopup.formPos = formPos;
		uD_FormationPopup.selectHeroCid = selectHeroCid;
		return uD_FormationPopup;
	}

	public static UD_FormationPopup Create(FormationHeroData formationHeroData)
	{
		return Create(formationHeroData.formation.formId, formationHeroData.pos, formationHeroData.cid);
	}

	public override void OnPoolReset()
	{
		formId = 0;
		formPos = 0;
		selectHeroCid = 0;
	}
}
