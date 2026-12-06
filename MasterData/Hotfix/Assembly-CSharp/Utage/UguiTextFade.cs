using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace Utage;

public class UguiTextFade : Outline
{
	public int copyCount = 16;

	public float startDelay = 0.1f;

	public float textSpeed = 0.1f;

	public float fadeTime = 0.2f;

	public bool isEnd;

	private int vertsCount = 6;

	public float totaltime;

	private int charCount;

	private Graphic g;

	private Text text;

	private string srcText;

	private UguiNovelTextGenerator generator;

	private List<UguiNovelTextCharacter> chars = new List<UguiNovelTextCharacter>();

	public bool Pause { get; set; }

	protected override void Start()
	{
		base.Start();
		g = GetComponent<Graphic>();
		text = GetComponent<Text>();
		generator = gameObject.GetComponent<UguiNovelTextGenerator>();
	}

	private void Update()
	{
		if (Application.isPlaying && !Pause)
		{
			srcText = text.text;
			totaltime += Time.deltaTime;
			g.SetVerticesDirty();
		}
	}

	public void Init(float textSpeed)
	{
		totaltime = -0.3f;
		charCount = 0;
		isEnd = false;
		this.textSpeed = textSpeed;
	}

	protected override void OnDestroy()
	{
		Init(0f);
	}

	public override void ModifyMesh(VertexHelper vh)
	{
		if (!IsActive() || IsDestroyed() || string.IsNullOrEmpty(srcText))
		{
			return;
		}
		chars.Clear();
		foreach (UguiNovelTextCharacter characterData in generator.Info.CharacterDataList)
		{
			if (!characterData.IsBr && !characterData.IsBlank && characterData.IsVisible)
			{
				chars.Add(characterData);
			}
		}
		if (chars.Count != 0)
		{
			List<UIVertex> vertices = ListPool<UIVertex>.Get();
			vh.GetUIVertexStream(vertices);
			if (vertices.Count != chars.Count * vertsCount)
			{
				vertsCount = vertices.Count / chars.Count;
			}
			TextAlpha(ref vertices);
			ModifyVerticesSub(vertices);
			vh.Clear();
			vh.AddUIVertexTriangleStream(vertices);
			ListPool<UIVertex>.Release(vertices);
		}
	}

	private void ModifyVerticesSub(List<UIVertex> verts)
	{
		int start = 0;
		int count = verts.Count;
		for (int i = 0; i < copyCount; i++)
		{
			float x = Mathf.Sin((float)Math.PI * 2f * (float)i / (float)copyCount) * effectDistance.x;
			float y = Mathf.Cos((float)Math.PI * 2f * (float)i / (float)copyCount) * effectDistance.y;
			ApplyShadow(verts, effectColor, start, verts.Count, x, y);
			start = count;
			count = verts.Count;
		}
	}

	private void TextAlpha(ref List<UIVertex> vertices)
	{
		if (isEnd)
		{
			return;
		}
		List<UIVertex> list = new List<UIVertex>();
		int num = charCount * vertsCount;
		if (charCount >= Enumerable.Count(generator.Info.CharacterDataList, (UguiNovelTextCharacter c) => !c.IsBr) - 1)
		{
			isEnd = true;
			return;
		}
		for (int num2 = 0; num2 < num; num2++)
		{
			list.Add(vertices.get_Item(num2));
		}
		for (int num3 = charCount; num3 < chars.Count; num3++)
		{
			float num4 = (totaltime - textSpeed * (float)num3 - startDelay) / 0.2f;
			for (int num5 = 0; num5 < vertsCount; num5++)
			{
				UIVertex item = vertices.get_Item(num5 + num3 * vertsCount);
				num4 = Mathf.Clamp01(num4);
				if (num4 >= 1f)
				{
					charCount = num3;
				}
				else
				{
					item.color.a = (byte)(255f * num4);
				}
				list.Add(item);
			}
		}
		vertices = list;
	}

	public void Skip()
	{
		totaltime = 99999f;
	}
}
