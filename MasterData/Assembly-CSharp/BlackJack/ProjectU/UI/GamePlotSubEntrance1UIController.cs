using BlackJack.BJFramework.Runtime.Prefab;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

internal class GamePlotSubEntrance1UIController : GamePlotSubEntranceUIControllerBase
{
	[AutoBind("./Bar/Progress", AutoBindAttribute.InitState.NotInit, false)]
	public Image m_progressImage;

	[AutoBind("./Bar/Text", AutoBindAttribute.InitState.NotInit, false)]
	public Text m_progressValue;

	public override void UpdateProgress()
	{
		m_progressImage.fillAmount = CurrentProgress;
		m_progressValue.SetTextSafely($"{Mathf.FloorToInt(CurrentProgress * 100f)}%");
	}
}
