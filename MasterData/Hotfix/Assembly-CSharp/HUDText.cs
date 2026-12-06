using System.Collections.Generic;
using UnityEngine;

public class HUDText : MonoBehaviour
{
	protected class Entry
	{
		public float time;

		public float stay;

		public float offset;

		public UIWidget widget;

		public Vector2 size = Vector2.zero;

		public bool enlarge;

		public float scale;

		public float movementStart => time + stay;
	}

	public GameObject Root;

	public UIAtlas SpriteAtlas;

	public float Duration;

	public float Padding;

	public AnimationCurve offsetCurve = new AnimationCurve(new Keyframe(0f, 0f), new Keyframe(3f, 40f));

	public AnimationCurve alphaCurve = new AnimationCurve(new Keyframe(1f, 1f), new Keyframe(3f, 0f));

	public GameObject KillTips;

	protected List<Entry> mList = new List<Entry>();

	protected List<Entry> mUnused = new List<Entry>();

	private int counter;

	public bool Showing => mList.Count != 0;

	protected static int Comparison(Entry a, Entry b)
	{
		if (a.movementStart < b.movementStart)
		{
			return -1;
		}
		if (a.movementStart > b.movementStart)
		{
			return 1;
		}
		return 0;
	}

	public bool IsTextVisible(string text)
	{
		foreach (Entry m in mList)
		{
			UILabel uILabel = m.widget as UILabel;
			if (uILabel != null && uILabel.text == text)
			{
				Delete(m);
				return false;
			}
		}
		return false;
	}

	public UISprite AddSprite(string spriteName, int width = 0, int height = 0)
	{
		if (!enabled)
		{
			return null;
		}
		UISpriteData sprite = SpriteAtlas.GetSprite(spriteName);
		if (sprite == null)
		{
			return null;
		}
		UISprite uISprite = Root.AddSprite(SpriteAtlas, spriteName);
		uISprite.width = ((width == 0) ? sprite.width : width);
		uISprite.height = ((height == 0) ? sprite.height : height);
		uISprite.pivot = UIWidget.Pivot.Bottom;
		Entry entry = Create(uISprite);
		entry.stay = Duration;
		entry.size = Vector2.one;
		mList.Sort(Comparison);
		return uISprite;
	}

	public UILabel AddLabel(string text, Font font, Color color, int fontSize, bool openBBcode = true)
	{
		if (!enabled)
		{
			return null;
		}
		UILabel uILabel = Root.AddWidget<UILabel>();
		uILabel.trueTypeFont = font;
		uILabel.fontSize = fontSize;
		uILabel.supportEncoding = openBBcode;
		uILabel.text = text;
		uILabel.color = color;
		uILabel.overflowMethod = UILabel.Overflow.ResizeFreely;
		uILabel.pivot = UIWidget.Pivot.Center;
		Entry entry = Create(uILabel);
		entry.stay = Duration;
		entry.size = Vector2.one;
		mList.Sort(Comparison);
		return uILabel;
	}

	protected virtual void OnDisable()
	{
		int num = mList.Count;
		while (num > 0)
		{
			Entry entry = mList.get_Item(--num);
			if (entry.widget != null)
			{
				entry.widget.enabled = false;
			}
			else
			{
				mList.RemoveAt(num);
			}
		}
	}

	protected virtual void Update()
	{
		float realtimeSinceStartup = Time.realtimeSinceStartup;
		Keyframe[] keys = offsetCurve.keys;
		Keyframe[] keys2 = alphaCurve.keys;
		float time = keys[keys.Length - 1].time;
		float time2 = keys2[keys2.Length - 1].time;
		float num = Mathf.Max(time, time2);
		int num2 = mList.Count;
		while (num2 > 0)
		{
			Entry entry = mList.get_Item(--num2);
			float num3 = realtimeSinceStartup - entry.movementStart;
			entry.offset = offsetCurve.Evaluate(num3);
			float alpha = alphaCurve.Evaluate(num3);
			UIWidget[] componentsInChildren = entry.widget.GetComponentsInChildren<UIWidget>(includeInactive: true);
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				componentsInChildren[i].alpha = alpha;
			}
			if (entry.enlarge)
			{
				entry.scale += Time.deltaTime * 8f;
				if (entry.scale > 1.5f)
				{
					entry.scale = 1.2f;
					entry.enlarge = false;
				}
			}
			else
			{
				entry.scale -= Time.deltaTime * 8f;
				if (entry.scale < 1f)
				{
					entry.scale = 1f;
				}
			}
			entry.widget.cachedTransform.localScale = new Vector3(entry.size.x * entry.scale, entry.size.y * entry.scale, 1f);
			if (num3 > num)
			{
				Delete(entry);
			}
			else
			{
				entry.widget.enabled = true;
			}
		}
		float a = 0f;
		int num4 = mList.Count;
		while (num4 > 0)
		{
			Entry entry2 = mList.get_Item(--num4);
			a = Mathf.Max(a, entry2.offset);
			entry2.widget.cachedTransform.localPosition = new Vector3(0f, a, -10f);
			a += Mathf.Round(entry2.widget.cachedTransform.localScale.y + Padding);
		}
	}

	protected Entry Create(UIWidget widget)
	{
		Entry entry = null;
		if (mUnused.Count > 0)
		{
			entry = mUnused.get_Item(mUnused.Count - 1);
			mUnused.RemoveAt(mUnused.Count - 1);
		}
		if (entry == null)
		{
			entry = new Entry();
			counter++;
		}
		if (entry != null)
		{
			entry.time = Time.realtimeSinceStartup;
			entry.widget = widget;
			int num = NGUITools.CalculateNextDepth(Root);
			if (num < 20)
			{
				num = 20;
			}
			entry.widget.depth = num;
			entry.widget.cachedTransform.localScale = new Vector3(0.01f, 0.01f, 0.01f);
			entry.widget.gameObject.SetActive(value: true);
			entry.scale = 0.8f;
			entry.offset = 0f;
			entry.enlarge = true;
			mList.Add(entry);
			int i = 0;
			for (int count = mList.Count; i < count; i++)
			{
				mList.get_Item(i).stay -= Duration * (float)(count - i - 1);
			}
		}
		return entry;
	}

	protected void Delete(Entry ent)
	{
		mList.Remove(ent);
		mUnused.Add(ent);
		ent.widget.gameObject.SetActive(value: false);
		Object.Destroy(ent.widget.gameObject);
		ent.widget = null;
	}

	private void Awake()
	{
		if (Root == null)
		{
			Root = gameObject;
		}
	}
}
