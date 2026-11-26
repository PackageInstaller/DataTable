using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class CellPamiVoice : UIModule
{
	private const string ICON_PLAY = "rect_play";

	private const string ICON_PAUSE = "rect_pause";

	private const string LISTEN_ANIM = "listen_anim";

	protected BinderWrap<bool> p_iconPlay;

	protected BinderWrap<bool> p_iconPause;

	protected Animator p_listenAnimator;

	private static readonly int s_isPlaying = Animator.StringToHash("isPlaying");

	public override void BindComponent()
	{
		base.BindComponent();
		p_iconPlay = new BinderWrap<bool>("rect_play", bind);
		p_iconPause = new BinderWrap<bool>("rect_pause", bind);
		p_listenAnimator = bind.GetComponent<Animator>("listen_anim");
	}

	public override void Created()
	{
		p_iconPlay.value = true;
		p_iconPause.value = false;
		p_listenAnimator.SetBool(s_isPlaying, value: false);
	}

	public void Play()
	{
		p_iconPlay.value = false;
		p_iconPause.value = true;
		p_listenAnimator.SetBool(s_isPlaying, value: true);
	}

	public void Stop()
	{
		p_iconPlay.value = true;
		p_iconPause.value = false;
		p_listenAnimator.SetBool(s_isPlaying, value: false);
	}
}
