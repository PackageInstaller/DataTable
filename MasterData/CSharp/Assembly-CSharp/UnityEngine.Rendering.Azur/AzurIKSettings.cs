using UnityEngine.Rendering.Azur.Quality;

namespace UnityEngine.Rendering.Azur;

public class AzurIKSettings : AzurQualityBase
{
	public QualityItemBool IKActive = new QualityItemBool(defaultValue: true);

	public QualityItemBool MagicClothActive = new QualityItemBool(defaultValue: true);

	public override void RegisterItem(QualityAgent agent)
	{
		agent.RegisterToggle(IKActive, "EnableIK");
		agent.RegisterToggle(MagicClothActive, "EnableMagicCloth");
	}
}
