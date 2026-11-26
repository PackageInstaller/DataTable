using System;
using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.UI;
using UnityEngine;
using UnityEngine.UI;

namespace Lens.Gameplay.UI;

public class ModulePetBoxRating : UIModule
{
	private const string BIND_GRADE_BAR = "gradeBar";

	private const string BIND_GRADE_BG = "gradeBg";

	private const string BIND_TXT_GRADE_TOP = "txt_grade_top";

	private const string BIND_TXT_GRADE_NORMAL = "txt_grade_normal";

	private const string BIND_ICON_GRADE_RANK = "icon_grade_rank";

	private const string BIND_TOGGLE_IS_TOP = "toggle_isTop";

	private const string BIND_TXT_SCAN_LEVEL = "txt_scan_lavel";

	private const string COLOR_TXT = "color_txt";

	private const string BIND_COMPONENT_IMG_ICON_RATING = "Img_icon_rating";

	private Image m_imgIconRating;

	public bool ApplyTxtColor;

	public override void BindComponent()
	{
		base.BindComponent();
		m_imgIconRating = bind.GetComponent<Image>("Img_icon_rating");
	}

	public override void Created()
	{
	}

	public void SetScanLevel(int scanId)
	{
		TDCommonItem data = TDBaseTable<TDCommonItemTable, TDCommonItem, int>.GetData(scanId);
		bind.SetString("txt_scan_lavel", (data != null) ? data.name.value : string.Empty);
	}

	public void SetGrade(int grade, int petRank, int petRare)
	{
		bind.SetBool("gradeBar", val: true);
		int num = CalcGradeRank(grade, petRank, petRare, out var groupCount);
		ApplyGradeRank(num, grade.ToString(), grade.ToString(), num == groupCount);
	}

	public void SetLockGrade(int rank)
	{
		bind.SetBool("gradeBar", val: true);
		ApplyGradeRank(rank, "???", "???", isTop: false);
	}

	public void SetLockGradeAndRank()
	{
		bind.SetBool("gradeBar", val: false);
	}

	private void ApplyGradeRank(int rank, string topText, string normalText, bool isTop)
	{
		if (rank <= 0)
		{
			rank = 1;
		}
		TDPetGrade data = TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetData(rank);
		bind.SetString("gradeBg", GetFirst(data.gradeBackground));
		bind.SetString("icon_grade_rank", GetFirst(data.gradeScore));
		bind.SetString("txt_grade_top", topText);
		bind.SetString("txt_grade_normal", normalText);
		bind.SetBool("toggle_isTop", isTop);
		m_imgIconRating?.SetNativeSize();
		ColorUtility.TryParseHtmlString("#7379c3", out var color);
		bind.SetColor("color_txt", (ApplyTxtColor && rank % 9 == 0) ? color : Color.white);
	}

	private int CalcGradeRank(int grade, int petRank, int petRare, out int groupCount)
	{
		grade = Math.Max(grade, TDGameTable.GetData("PET_GRADE_SCORE_MIN").intVal);
		List<TDPetGrade> list = new List<TDPetGrade>();
		foreach (KeyValuePair<int, TDPetGrade> item in TDBaseTable<TDPetGradeTable, TDPetGrade, int>.GetInstance())
		{
			TDPetGrade value = item.Value;
			if (value.petRank == petRank && value.petRare == petRare)
			{
				list.Add(value);
			}
		}
		list.Sort((TDPetGrade a, TDPetGrade b) => a.grade.get_Item(0).CompareTo(b.grade.get_Item(0)));
		groupCount = list.Count;
		for (int num = 0; num < list.Count; num++)
		{
			List<int> grade2 = list.get_Item(num).grade;
			if (grade >= grade2.get_Item(0) && grade <= grade2.get_Item(1))
			{
				return num + 1;
			}
		}
		return 1;
	}

	private static string GetFirst(string[] arr)
	{
		if (arr == null || arr.Length == 0)
		{
			return string.Empty;
		}
		return arr[0];
	}
}
