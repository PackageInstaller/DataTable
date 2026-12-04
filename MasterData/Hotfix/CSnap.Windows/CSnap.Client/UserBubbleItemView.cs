using CSnap.UIFramework;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class UserBubbleItemView : AUIItemView
{
	private const int BaseChatMsgWeight = 60;

	private const int BaseChatMsgHeight = 36;

	private const int EmojiSize = 128;

	[SerializeField]
	private Animation[] aryAnim;

	[SerializeField]
	private UITextMeshPro text;

	[SerializeField]
	private Image img;

	public void SetText(string str)
	{
		if (text != null)
		{
			text.richText = false;
			text.SetText(str);
			SetImgShowOrHide(isShow: false);
		}
	}

	public void SetText(ulong id)
	{
		if (text != null)
		{
			text.richText = false;
			text.SetText(id);
			SetImgShowOrHide(isShow: false);
		}
	}

	public void SetText(ulong id, params ulong[] ary)
	{
		if (text != null)
		{
			text.SetText(id, ary);
			SetImgShowOrHide(isShow: false);
		}
	}

	public void SetText(ulong id, params object[] ary)
	{
		if (text != null)
		{
			text.SetText(id, ary);
			SetImgShowOrHide(isShow: false);
		}
	}

	public bool SetImg(int id, bool isGif)
	{
		if (img != null && UIUtils.SetImage(id, img))
		{
			SetImgShowOrHide(isShow: true);
			if (isGif)
			{
				img.material = UIUtils.GifMaterial;
			}
			else
			{
				img.material = null;
			}
			return true;
		}
		SetImgShowOrHide(isShow: false);
		return false;
	}

	private void SetImgShowOrHide(bool isShow)
	{
		if (isShow)
		{
			text.transform.localScale = Vector3.zero;
			img.transform.localScale = Vector3.one;
		}
		else
		{
			text.transform.localScale = Vector3.one;
			img.transform.localScale = Vector3.zero;
		}
	}

	public Vector2 CalcuRect(float maxWidth, bool isEmoji = false)
	{
		Vector2 vector = new Vector2(60f, 36f);
		if (isEmoji)
		{
			vector.x += 128f;
			vector.y += 128f;
		}
		else
		{
			Vector2 vector2 = new Vector2(maxWidth - 60f, float.PositiveInfinity);
			Vector2 preferredValues = text.GetPreferredValues(text.text, vector2.x, vector2.y);
			vector += preferredValues;
			if (vector.x > maxWidth)
			{
				vector.x = maxWidth;
			}
		}
		(transform as RectTransform).sizeDelta = vector;
		return vector;
	}
}
