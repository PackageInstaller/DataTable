using System.Collections.Generic;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.BJFramework.Runtime.UI;

[AddComponentMenu("UI/BlackJack/TextTypeWriterUIController")]
public class TextTypeWriterUIController : MonoBehaviour
{
	private struct FadeEntry
	{
		public int index;

		public string text;

		public float alpha;
	}

	public int charsPerSecond = 20;

	public float fadeInTime;

	public bool AutoStart = true;

	private Text mText;

	protected Color mTextColor;

	private string mFullText = "";

	private int mCurrentOffset;

	private float mNextChar;

	private bool mReset = true;

	private bool mActive;

	private List<FadeEntry> mFade = new List<FadeEntry>();

	public bool isActive => mActive;

	public void ResetToBeginning()
	{
		Finish();
		mReset = true;
		mActive = true;
	}

	public void Finish()
	{
		if (mActive)
		{
			mActive = false;
			if (!mReset)
			{
				mCurrentOffset = mFullText.Length;
				mFade.Clear();
				mText.text = mFullText;
			}
		}
	}

	public void StartTypeWriter()
	{
		mReset = true;
		mActive = true;
	}

	private void OnEnable()
	{
		if (AutoStart)
		{
			mReset = true;
			mActive = true;
		}
	}

	protected string GetAlphaColor(float _1)
	{
		if (_1 > 1f)
		{
			_1 = 1f;
		}
		return ColorUtility.ToHtmlStringRGBA(new Color(mTextColor.r, mTextColor.g, mTextColor.b, _1));
	}

	private void Update()
	{
		if (!mActive)
		{
			return;
		}
		if (mReset)
		{
			mCurrentOffset = 0;
			mReset = false;
			mText = GetComponent<Text>();
			mFullText = mText.text;
			mTextColor = mText.color;
			mFade.Clear();
			mNextChar = 0f;
		}
		while (mCurrentOffset < mFullText.Length && mNextChar <= Time.realtimeSinceStartup)
		{
			int num = mCurrentOffset;
			charsPerSecond = Mathf.Max(1, charsPerSecond);
			mCurrentOffset++;
			float num2 = 1f / (float)charsPerSecond;
			if (mNextChar == 0f)
			{
				mNextChar = Time.realtimeSinceStartup + num2;
			}
			else
			{
				mNextChar += num2;
			}
			if (fadeInTime != 0f)
			{
				FadeEntry item = new FadeEntry
				{
					index = num,
					alpha = 0f,
					text = mFullText.Substring(num, mCurrentOffset - num)
				};
				mFade.Add(item);
			}
			else
			{
				mText.text = mFullText.Substring(0, mCurrentOffset);
			}
		}
		if (mFade.Count != 0)
		{
			int num3 = 0;
			while (num3 < mFade.Count)
			{
				FadeEntry value = mFade.get_Item(num3);
				value.alpha += Time.deltaTime / fadeInTime;
				if (value.alpha < 1f)
				{
					mFade.set_Item(num3, value);
					num3++;
				}
				else
				{
					mFade.RemoveAt(num3);
				}
			}
			if (mFade.Count == 0)
			{
				mText.text = mFullText.Substring(0, mCurrentOffset);
				return;
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < mFade.Count; i++)
			{
				FadeEntry fadeEntry = mFade.get_Item(i);
				if (i == 0)
				{
					stringBuilder.Append(mFullText.Substring(0, fadeEntry.index));
				}
				stringBuilder.Append("<color=#");
				stringBuilder.Append(GetAlphaColor(fadeEntry.alpha));
				stringBuilder.Append(">");
				stringBuilder.Append(fadeEntry.text);
				stringBuilder.Append("</color>");
			}
			mText.text = stringBuilder.ToString();
		}
		else if (mCurrentOffset == mFullText.Length)
		{
			mActive = false;
		}
	}
}
