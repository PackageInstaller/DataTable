using System;
using System.Collections.Generic;

namespace Lens.Gameplay.Modules.BigWorld.UI;

[Serializable]
public class DamageTextAnimationBakedData
{
	public string prefabPath;

	public List<AnimationBakedData> BakedDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> globalBakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> additionBakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> upIcon1BakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> upIcon2BakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> upIcon3BakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedData> arrowBakeDatas = new List<AnimationBakedData>();

	public List<AnimationBakedDataObject> textureEffectBakeDatas = new List<AnimationBakedDataObject>();

	public ETexureSizeType bigTexType;

	public ETexureSizeType middleTexType;

	public ETexureSizeType smallTexType;

	public string fontName;

	public float time;

	public float maxWidth;

	public int id;

	public float height;

	public float maxWidthScale;

	public int fontSize;

	public int fontType;

	public float interval;

	public float fontSpaceX;

	public float defaultUvSpaceX = 48f;

	public DamageTextDistributionInfo damageTextDistributionInfo;

	public bool enableUpIcon;

	public float upIconOffset;

	public float upIconDelayTime;

	public bool additionCow;

	public int additionFontType;

	public AdditionFontInfo additionCowFontInfo;

	public ElementIconInfo elementIconInfo;

	public TextureEffectInfo textureEffectInfo;

	public ReverberationInfo reverberationInfo;

	public KiBoIconInfo kiBoIconInfo;
}
