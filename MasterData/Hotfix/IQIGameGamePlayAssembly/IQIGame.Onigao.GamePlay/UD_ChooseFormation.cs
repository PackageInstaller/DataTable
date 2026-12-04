using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;

namespace IQIGame.Onigao.GamePlay;

public class UD_ChooseFormation : UIBaseData
{
	public int chooseFormId { get; set; }

	public static UD_ChooseFormation Create(int formId)
	{
		UD_ChooseFormation uD_ChooseFormation = ClassPool<UD_ChooseFormation>.Get();
		uD_ChooseFormation.chooseFormId = formId;
		return uD_ChooseFormation;
	}

	public override void OnPoolReset()
	{
		chooseFormId = 0;
	}
}
