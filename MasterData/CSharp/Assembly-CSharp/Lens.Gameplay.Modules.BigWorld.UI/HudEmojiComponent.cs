using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Log;
using Lens.Framework.Animancer;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur.WorldHud;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudEmojiComponent : HudSubBaseComponent
{
	public AnimancerComponent animancer;

	public LUIStateController elementStateController;

	private const string HUD_EMOJI_CLIP_PATH = "Program/HudMsg/Animation/anim_petpuzzle_{0}.anim";

	private AssetOperation m_AssetOperation;

	public override void Reset2Cache()
	{
		m_AssetOperation.Dispose();
		base.Reset2Cache();
	}

	public override void Refresh()
	{
		PetEmojToken petEmojToken = (PetEmojToken)m_UserToken;
		if (string.IsNullOrEmpty(petEmojToken.emojiName))
		{
			m_View.SetVisible(visible: false);
			return;
		}
		m_View.SetVisible(visible: true);
		ShowEmoji(petEmojToken.emojiName, petEmojToken.elementalType);
	}

	public void ShowEmoji(string emojiName, EDamageElementalType elementalType = EDamageElementalType.None)
	{
		string text = StringTool.Format("Program/HudMsg/Animation/anim_petpuzzle_{0}.anim", emojiName);
		m_AssetOperation.Dispose();
		m_AssetOperation = AssetManager.Instance.LoadAssetSync<AnimationClip>(text, EAssetOperationModule.UI);
		AnimationClip asset = m_AssetOperation.GetAsset<AnimationClip>();
		if ((bool)asset)
		{
			animancer.Play(asset);
		}
		else
		{
			MJLog.LogError("未找到动画资源: {0}", text);
		}
		elementStateController.SetToUIState(elementalType.ToString());
	}
}
