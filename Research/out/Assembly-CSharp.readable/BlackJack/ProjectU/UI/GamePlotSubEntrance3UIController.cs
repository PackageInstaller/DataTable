using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntrance3UIController : GamePlotSubEntranceUIControllerBase
{
	[AutoBind("./BarGroup/Bar/BarImage", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImage;

	[AutoBind("./BarGroup/Bar/ValueText", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValue;

	public override void UpdateProgress()
	{
		m_progressImage.fillAmount = CurrentProgress;
		m_progressValue.SetTextSafely($"{Mathf.FloorToInt(CurrentProgress * 100f)}%");
	}
}
