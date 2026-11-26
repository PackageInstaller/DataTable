using System;
using System.Collections.Generic;
using Lens.Framework;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class DamageTextDataInfo : IClass
{
	public List<DamageTextCowInfo> textCowInfos = new List<DamageTextCowInfo>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public int normalTextCount { get; private set; }

	public int textCount { get; private set; }

	public void OnReset()
	{
		for (int i = 0; i < textCowInfos.Count; i++)
		{
			ClassManager.Free(textCowInfos.get_Item(i));
		}
		textCowInfos.Clear();
		textCount = 0;
		normalTextCount = 0;
	}

	public void Init(Func<int, int, int> OnGetSpacingCompensation)
	{
		for (int i = 0; i < textCowInfos.Count; i++)
		{
			textCount += textCowInfos.get_Item(i).Count;
			if (textCowInfos.get_Item(i).cowType == DamageTextCowInfo.ECowType.NormalText)
			{
				normalTextCount = textCowInfos.get_Item(i).Count;
			}
			textCowInfos.get_Item(i).Init(OnGetSpacingCompensation);
		}
	}
}
