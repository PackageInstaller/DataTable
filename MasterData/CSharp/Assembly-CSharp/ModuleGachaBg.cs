using Azur.Gameplay.UI;
using Lens.Framework.UI;
using UnityEngine;

public class ModuleGachaBg : UIModule
{
	protected const string IMG_BG = "img_Bg";

	protected const string IMG_BLACK = "img_Black";

	protected const string IMG_WHITE = "img_White";

	protected const string IMG_ROLE = "img_Role";

	protected LImage m_imgBg;

	protected LImage m_imgBlack;

	protected LImage m_imgWhite;

	protected LImage m_imgRole;

	protected const string texFolder = "Assets/ResourcesAssets/UI/Texture/GachaBg/";

	protected const string bgName = "GachaComBg/tex_gacha_bg_{0}__z81.png";

	private const string blackName = "GachaComMaskBlack/tex_gacha_bg_{0}_left01__z81.png";

	private const string whiteName = "GachaComMaskWhite/tex_gacha_bg_{0}_right01__z81.png";

	private const string characterName = "GachaComRole/tex_gacha_bg_charactor_{0}.png";

	private Animator animator;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgBg = bind.GetComponent<LImage>("img_Bg");
		m_imgBlack = bind.GetComponent<LImage>("img_Black");
		m_imgWhite = bind.GetComponent<LImage>("img_White");
		m_imgRole = bind.GetComponent<LImage>("img_Role");
	}

	public override void Created()
	{
		animator = gameObject.GetComponent<Animator>();
	}

	public override void OnShow()
	{
		base.OnShow();
		if (animator != null)
		{
			animator.SetBool("Show", value: true);
		}
	}

	public virtual void SetData(int poolId)
	{
		string path = "Assets/ResourcesAssets/UI/Texture/GachaBg/" + $"GachaComBg/tex_gacha_bg_{poolId}__z81.png";
		string path2 = "Assets/ResourcesAssets/UI/Texture/GachaBg/" + $"GachaComMaskBlack/tex_gacha_bg_{poolId}_left01__z81.png";
		string whiteSpritePath = GetWhiteSpritePath(poolId);
		string path3 = "Assets/ResourcesAssets/UI/Texture/GachaBg/" + $"GachaComRole/tex_gacha_bg_charactor_{poolId}.png";
		if (m_imgBg != null)
		{
			m_imgBg.LoadSprite(path, isAtlas: false);
		}
		if (m_imgBlack != null)
		{
			m_imgBlack.LoadSprite(path2, isAtlas: false);
		}
		if (m_imgWhite != null)
		{
			m_imgWhite.LoadSprite(whiteSpritePath, isAtlas: false);
		}
		if (m_imgRole != null)
		{
			m_imgRole.LoadSprite(path3, isAtlas: false);
		}
	}

	protected virtual string GetWhiteSpritePath(int poolId)
	{
		return "Assets/ResourcesAssets/UI/Texture/GachaBg/" + $"GachaComMaskWhite/tex_gacha_bg_{poolId}_right01__z81.png";
	}

	public void SetAnimatorShow(bool show)
	{
		if (animator != null)
		{
			animator.SetBool("Show", show);
			animator.Update(0f);
		}
	}

	public virtual void SetData(GachaPoolItem gachaPoolItem)
	{
	}
}
