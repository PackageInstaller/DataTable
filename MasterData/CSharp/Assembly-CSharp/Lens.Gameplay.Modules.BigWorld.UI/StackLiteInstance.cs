using System;
using Lens.Framework.UI;
using UnityEngine;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public sealed class StackLiteInstance : MonoBehaviour
{
	[SerializeField]
	private int m_definitionVersion;

	[SerializeField]
	private SingleEffectInfoComponent m_info;

	[SerializeField]
	private StackLiteGraphic[] m_graphics;

	[SerializeField]
	private LImage[] m_proxies;

	[SerializeField]
	private bool[] m_proxyEnabled;

	[SerializeField]
	private LImage[] m_images;

	[SerializeField]
	private Animation[] m_animations;

	[SerializeField]
	private Sprite[] m_numbers;

	[SerializeField]
	private Sprite[] m_outlines;

	[SerializeField]
	private int[] m_spacing;

	[SerializeField]
	private int m_mode;

	private readonly int[] m_digits = new int[7];

	private bool m_graphicsFailed;

	private int m_lastDamage = -1;

	private bool m_lastCritical;

	[NonSerialized]
	public StackLitePrototype owner;

	public SingleEffectInfoComponent Info => m_info;

	public int GraphicCount => m_graphics?.Length ?? 0;

	public int ProxyCount => m_proxies?.Length ?? 0;

	public bool UsesMergedGraphics
	{
		get
		{
			if (m_mode == 2)
			{
				return !m_graphicsFailed;
			}
			return false;
		}
	}

	public bool ValidateDefinition(out string failure)
	{
		failure = null;
		if (m_definitionVersion != 1 || m_info == null || m_info.gameObject != gameObject || m_info.numberList == null || m_info.criticalNumberList == null || m_images == null || m_images.Length == 0 || m_animations == null || m_graphics == null || m_graphics.Length == 0 || m_proxies == null || m_proxies.Length == 0 || m_proxyEnabled == null || m_proxyEnabled.Length != m_proxies.Length || m_spacing == null || m_spacing.Length != 100)
		{
			failure = "静态大跳字预制引用未完整烘焙；请执行 Prepare Static Prefab Structure。";
			return false;
		}
		SingleEffectNumberInfoComponent numberList = m_info.numberList;
		SingleEffectNumberInfoComponent criticalNumberList = m_info.criticalNumberList;
		if (!numberList.transform.IsChildOf(transform) || !criticalNumberList.transform.IsChildOf(transform) || numberList.bakedLayout == null || criticalNumberList.bakedLayout == null)
		{
			failure = "静态数字布局引用未映射到当前实例。";
			return false;
		}
		if (!numberList.bakedLayout.Validate(numberList, out failure) || !criticalNumberList.bakedLayout.Validate(criticalNumberList, out failure))
		{
			return false;
		}
		LImage[] images = m_images;
		foreach (LImage lImage in images)
		{
			if (lImage == null || !lImage.transform.IsChildOf(transform))
			{
				failure = "图片引用未映射到当前实例。";
				return false;
			}
		}
		images = m_proxies;
		foreach (LImage lImage2 in images)
		{
			if (lImage2 == null || !lImage2.transform.IsChildOf(transform))
			{
				failure = "合并源引用未映射到当前实例。";
				return false;
			}
		}
		Animation[] animations = m_animations;
		foreach (Animation animation in animations)
		{
			if (animation == null || !animation.transform.IsChildOf(transform))
			{
				failure = "动画引用未映射到当前实例。";
				return false;
			}
		}
		StackLiteGraphic[] graphics = m_graphics;
		foreach (StackLiteGraphic stackLiteGraphic in graphics)
		{
			if (stackLiteGraphic == null || !stackLiteGraphic.transform.IsChildOf(transform) || !stackLiteGraphic.ValidateBindings(out failure))
			{
				if (failure == null)
				{
					failure = "预制合并节点引用丢失。";
				}
				return false;
			}
		}
		return true;
	}

	public void PrepareImages()
	{
		LImage[] images = m_images;
		foreach (LImage lImage in images)
		{
			if (lImage.IsLoading)
			{
				lImage.ClearLoadSpriteData();
			}
			lImage.UpdateSprite();
			lImage.SyncSpriteFrom(lImage);
		}
	}

	public bool InitializeRuntime(Sprite[] numbers, Sprite[] outlines, Material sharedMaterial, out string failure)
	{
		if (!ValidateDefinition(out failure))
		{
			return false;
		}
		if (numbers == null || outlines == null || numbers.Length != 10 || outlines.Length != 10 || sharedMaterial == null)
		{
			failure = "数字、描边或共享材质尚未就绪。";
			return false;
		}
		m_numbers = numbers;
		m_outlines = outlines;
		m_mode = 2;
		LImage[] proxies = m_proxies;
		for (int i = 0; i < proxies.Length; i++)
		{
			proxies[i].material = sharedMaterial;
		}
		for (int j = 0; j < 7; j++)
		{
			m_info.numberList.numberList[j].overrideSprite = numbers[0];
			m_info.numberList.numberOutlineList[j].overrideSprite = outlines[0];
			m_info.criticalNumberList.numberList[j].overrideSprite = numbers[0];
			m_info.criticalNumberList.numberOutlineList[j].overrideSprite = outlines[0];
		}
		StackLiteGraphic[] graphics = m_graphics;
		for (int i = 0; i < graphics.Length; i++)
		{
			if (!graphics[i].RetrySources(out failure))
			{
				return false;
			}
		}
		m_graphicsFailed = false;
		SetDrawing(merged: true);
		enabled = true;
		return true;
	}

	public bool SyncImagesFrom(StackLiteInstance source, out string failure)
	{
		if (!ValidateDefinition(out failure))
		{
			return false;
		}
		if (source == null || source.m_images.Length != m_images.Length)
		{
			failure = "实例图片绑定数量与模板不一致。";
			return false;
		}
		for (int i = 0; i < m_images.Length; i++)
		{
			m_images[i].SyncSpriteFrom(source.m_images[i]);
		}
		StackLiteGraphic[] graphics = m_graphics;
		for (int j = 0; j < graphics.Length; j++)
		{
			if (!graphics[j].RetrySources(out failure))
			{
				return false;
			}
		}
		return true;
	}

	public bool Validate(out string failure)
	{
		if (!ValidateDefinition(out failure))
		{
			return false;
		}
		if (m_mode != 2 || m_numbers == null || m_outlines == null || m_numbers.Length != 10 || m_outlines.Length != 10)
		{
			failure = "运行时数字资源未初始化。";
			return false;
		}
		StackLiteGraphic[] graphics = m_graphics;
		for (int i = 0; i < graphics.Length; i++)
		{
			if (!graphics[i].ValidateSources(out failure))
			{
				return false;
			}
		}
		return true;
	}

	private void SetDrawing(bool merged)
	{
		StackLiteGraphic[] graphics = m_graphics;
		for (int i = 0; i < graphics.Length; i++)
		{
			graphics[i].enabled = merged;
		}
		for (int j = 0; j < m_proxies.Length; j++)
		{
			m_proxies[j].enabled = !merged && m_proxyEnabled[j];
		}
	}

	public void PrimeBranches()
	{
		bool activeSelf = m_info.numberList.gameObject.activeSelf;
		bool activeSelf2 = m_info.criticalNumberList.gameObject.activeSelf;
		m_info.numberList.gameObject.SetActive(value: true);
		m_info.criticalNumberList.gameObject.SetActive(value: false);
		m_info.criticalNumberList.gameObject.SetActive(value: true);
		m_info.numberList.gameObject.SetActive(activeSelf);
		m_info.criticalNumberList.gameObject.SetActive(activeSelf2);
		Animation[] animations = m_animations;
		foreach (Animation animation in animations)
		{
			animation.Stop();
			if (!(animation.clip == null))
			{
				AnimationState animationState = animation.get_Item(animation.clip.name);
				if (!(animationState == null))
				{
					animationState.time = 0f;
					animation.Play(animation.clip.name);
					animation.Sample();
					animation.Stop();
				}
			}
		}
		m_info.numberList.gameObject.SetActive(activeSelf);
		m_info.criticalNumberList.gameObject.SetActive(activeSelf2);
	}

	public void UpdateDamage(int damage, bool critical)
	{
		if (m_lastDamage == damage && m_lastCritical == critical)
		{
			return;
		}
		m_lastDamage = damage;
		m_lastCritical = critical;
		int num = damage;
		int num2 = 0;
		while (num != 0 && num2 < m_digits.Length)
		{
			m_digits[num2++] = num % 10;
			num /= 10;
		}
		SingleEffectNumberInfoComponent singleEffectNumberInfoComponent = (critical ? m_info.criticalNumberList : m_info.numberList);
		m_info.criticalNumberList.gameObject.SetActive(critical);
		m_info.numberList.gameObject.SetActive(!critical);
		for (int i = 0; i < 7; i++)
		{
			RectTransform rectTransform = singleEffectNumberInfoComponent.goList[i];
			rectTransform.gameObject.SetActive(i < num2);
			if (i < num2)
			{
				int num3 = m_digits[i];
				LImage lImage = singleEffectNumberInfoComponent.numberList[i];
				lImage.overrideSprite = m_numbers[num3];
				lImage.SetNativeSize();
				int num4 = ((i > 0) ? m_spacing[num3 * 10 + m_digits[i - 1]] : 0);
				rectTransform.sizeDelta = new Vector2((float)num4 + lImage.rectTransform.rect.width - 57f, rectTransform.sizeDelta.y);
				singleEffectNumberInfoComponent.numberOutlineList[i].overrideSprite = m_outlines[num3];
			}
		}
		singleEffectNumberInfoComponent.ApplyBakedLayout();
		if (m_graphicsFailed)
		{
			bool flag = true;
			StackLiteGraphic[] graphics = m_graphics;
			for (int j = 0; j < graphics.Length; j++)
			{
				if (!graphics[j].RetrySources(out var _))
				{
					flag = false;
				}
			}
			if (flag)
			{
				SetDrawing(merged: true);
				m_graphicsFailed = false;
			}
		}
		RefreshGraphics();
	}

	public void BeginPlayback()
	{
		m_lastDamage = -1;
		m_info.numberList.gameObject.SetActive(value: true);
		m_info.criticalNumberList.gameObject.SetActive(value: false);
	}

	public void RefreshGraphics()
	{
		if (m_graphics == null || m_graphicsFailed)
		{
			return;
		}
		StackLiteGraphic[] graphics = m_graphics;
		for (int i = 0; i < graphics.Length; i++)
		{
			if (graphics[i].HasFailure)
			{
				m_graphicsFailed = true;
				owner?.RecordRenderFallback();
				SetDrawing(merged: false);
				return;
			}
		}
		graphics = m_graphics;
		for (int i = 0; i < graphics.Length; i++)
		{
			graphics[i].RefreshForRender();
		}
	}
}
