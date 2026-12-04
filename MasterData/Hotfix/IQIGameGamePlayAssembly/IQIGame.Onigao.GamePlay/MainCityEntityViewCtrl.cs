using System.Collections.Generic;
using CfgTable;
using IQIGame.Onigao.Framework;

namespace IQIGame.Onigao.GamePlay;

public class MainCityEntityViewCtrl : TEntityViewController
{
	private readonly Dictionary<ulong, MainCityBaseEntity.OccupationScope> _bubbleOccupations = new Dictionary<ulong, MainCityBaseEntity.OccupationScope>();

	protected override TViewEntity playerAvatarEntity => Singleton<MainCityModule>.Instance.mainController.regionCtrl.entityCtrl.playerAvatarEntity;

	protected override void OnBubbleStarted(TViewEntity entity, CfgEntityBubbleGroup config, ulong bubbleId)
	{
		if (entity is MainCityNormalEntity mainCityNormalEntity && (config.IsItFaceTo || config.IsItNPCImmovable))
		{
			_bubbleOccupations.Add(bubbleId, mainCityNormalEntity.OccupiedBy(MainCityOccupation.SpeechBubble));
		}
	}

	protected override void OnBubbleEnded(TViewEntity entity, ulong bubbleId, bool isDisposing)
	{
		if (_bubbleOccupations.TryGetValue(bubbleId, out var value))
		{
			_bubbleOccupations.Remove(bubbleId);
			if (isDisposing)
			{
				value.ReleaseWithoutResumingActions();
			}
			else
			{
				value.ReleaseAndResumeActions();
			}
		}
	}

	public override void Dispose()
	{
		base.Dispose();
	}
}
