using CSnap.Gameplay;
using Entitas;
using UnityEngine.UI;

namespace CSnap.Client;

public class UTCASkillLogicTimeOperator : IUTCAMonoOperator<UTCAPlayerSkillLogicTimeParam>, IUTCAMonoOperatorBase, IResetable
{
	public UITextMeshPro Text;

	public Image FillImg;

	public void Init()
	{
	}

	public void OperateMono(UTCAPlayerSkillLogicTimeParam param)
	{
		Text.text = IntToStringCache.ToStringCached(param.leftTime);
		FillImg.fillAmount = param.percent;
	}

	public void Dispose()
	{
		Text.text = "";
		Text = null;
		FillImg = null;
	}

	public void Reset()
	{
	}
}
