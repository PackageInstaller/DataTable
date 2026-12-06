using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InternalFilePanel
{
	public Text FileTittle1;

	public TextMeshProUGUI FileTxt1;

	public GameObject FileGroup1;

	public Text FileTittle2;

	public TextMeshProUGUI FileTxt2;

	public GameObject FileGroup2;

	public Text FileTittle3;

	public TextMeshProUGUI FileTxt3;

	public GameObject FileGroup3;

	public Text FileTittle4;

	public TextMeshProUGUI FileTxt4;

	public GameObject FileGroup4;

	public Text FileTittle5;

	public TextMeshProUGUI FileTxt5;

	public GameObject FileGroup5;

	public GameObject LockImage1;

	public GameObject LockImage2;

	public GameObject LockImage3;

	public GameObject LockImage4;

	public GameObject LockImage5;

	public GameObject UnLockImage1;

	public GameObject UnLockImage2;

	public GameObject UnLockImage3;

	public GameObject UnLockImage4;

	public GameObject UnLockImage5;

	private GameObject _Obj;

	public InternalFilePanel(GameObject obj, IReadOnlyDictionary<string, string> config)
	{
		InternalFilePanel internalFilePanel = this;
		_Obj = obj;
		GameObject FileObj1 = obj.transform.Find("File1").gameObject;
		GameObject FileObj2 = obj.transform.Find("File2").gameObject;
		GameObject FileObj3 = obj.transform.Find("File3").gameObject;
		GameObject FileObj4 = obj.transform.Find("File4").gameObject;
		GameObject FileObj5 = obj.transform.Find("File5").gameObject;
		FileTittle1 = FileObj1.transform.Find("Image/Text").GetComponent<Text>();
		FileTxt1 = FileObj1.transform.Find("desc").GetComponent<TextMeshProUGUI>();
		FileGroup1 = FileObj1.transform.Find("group").gameObject;
		LockImage1 = FileObj1.transform.Find("Image/lock").gameObject;
		UnLockImage1 = FileObj1.transform.Find("Image/open").gameObject;
		FileTittle2 = FileObj2.transform.Find("Image/Text").GetComponent<Text>();
		FileTxt2 = FileObj2.transform.Find("desc").GetComponent<TextMeshProUGUI>();
		FileGroup2 = FileObj2.transform.Find("group").gameObject;
		LockImage2 = FileObj2.transform.Find("Image/lock").gameObject;
		UnLockImage2 = FileObj2.transform.Find("Image/open").gameObject;
		FileTittle3 = FileObj3.transform.Find("Image/Text").GetComponent<Text>();
		FileTxt3 = FileObj3.transform.Find("desc").GetComponent<TextMeshProUGUI>();
		FileGroup3 = FileObj3.transform.Find("group").gameObject;
		LockImage3 = FileObj3.transform.Find("Image/lock").gameObject;
		UnLockImage3 = FileObj3.transform.Find("Image/open").gameObject;
		FileTittle4 = FileObj4.transform.Find("Image/Text").GetComponent<Text>();
		FileTxt4 = FileObj4.transform.Find("desc").GetComponent<TextMeshProUGUI>();
		FileGroup4 = FileObj4.transform.Find("group").gameObject;
		LockImage4 = FileObj4.transform.Find("Image/lock").gameObject;
		UnLockImage4 = FileObj4.transform.Find("Image/open").gameObject;
		FileTittle5 = FileObj5.transform.Find("Image/Text").GetComponent<Text>();
		FileTxt5 = FileObj5.transform.Find("desc").GetComponent<TextMeshProUGUI>();
		FileGroup5 = FileObj5.transform.Find("group").gameObject;
		LockImage5 = FileObj5.transform.Find("Image/lock").gameObject;
		UnLockImage5 = FileObj5.transform.Find("Image/open").gameObject;
		Common.ClearChilds(FileGroup1.transform);
		Common.ClearChilds(FileGroup2.transform);
		Common.ClearChilds(FileGroup3.transform);
		Common.ClearChilds(FileGroup4.transform);
		Common.ClearChilds(FileGroup5.transform);
		string[] array = config.get_Item("file1_desc").Split('#');
		string[] array2 = config.get_Item("file2_desc").Split('#');
		string[] array3 = config.get_Item("file3_desc").Split('#');
		string[] array4 = config.get_Item("file4_desc").Split('#');
		string[] array5 = config.get_Item("file5_desc").Split('#');
		bool flag = config.get_Item("file5_desc") == "-";
		FileObj5.SetActive(!flag);
		float num = 0f;
		if (array.Length > 1)
		{
			num -= 24f;
		}
		for (int i = 0; i < array.Length; i++)
		{
			CardFileDescFootItemCtrl item = CardFileDescFootItemCtrl.GetItem(FileGroup1);
			num += item.Show(array[i], (float changeSize) =>
			{
				FileObj1.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, FileObj1.GetComponent<RectTransform>().sizeDelta.y + changeSize + 20f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(internalFilePanel._Obj.GetComponent<RectTransform>());
			});
		}
		float num2 = 0f;
		if (array2.Length > 1)
		{
			num2 -= 24f;
		}
		for (int num3 = 0; num3 < array2.Length; num3++)
		{
			CardFileDescFootItemCtrl item2 = CardFileDescFootItemCtrl.GetItem(FileGroup2);
			num2 += item2.Show(array2[num3], (float changeSize) =>
			{
				FileObj2.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, FileObj2.GetComponent<RectTransform>().sizeDelta.y + changeSize + 20f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(internalFilePanel._Obj.GetComponent<RectTransform>());
			});
		}
		float num4 = 0f;
		if (array3.Length > 1)
		{
			num4 -= 24f;
		}
		for (int num5 = 0; num5 < array3.Length; num5++)
		{
			CardFileDescFootItemCtrl item3 = CardFileDescFootItemCtrl.GetItem(FileGroup3);
			num4 += item3.Show(array3[num5], (float changeSize) =>
			{
				FileObj3.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, FileObj3.GetComponent<RectTransform>().sizeDelta.y + changeSize + 20f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(internalFilePanel._Obj.GetComponent<RectTransform>());
			});
		}
		float num6 = 0f;
		if (array4.Length > 1)
		{
			num6 -= 24f;
		}
		for (int num7 = 0; num7 < array4.Length; num7++)
		{
			CardFileDescFootItemCtrl item4 = CardFileDescFootItemCtrl.GetItem(FileGroup4);
			num6 += item4.Show(array4[num7], (float changeSize) =>
			{
				FileObj4.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, FileObj4.GetComponent<RectTransform>().sizeDelta.y + changeSize + 20f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(internalFilePanel._Obj.GetComponent<RectTransform>());
			});
		}
		float num8 = 0f;
		if (array5.Length > 1)
		{
			num8 -= 24f;
		}
		for (int num9 = 0; num9 < array5.Length; num9++)
		{
			CardFileDescFootItemCtrl item5 = CardFileDescFootItemCtrl.GetItem(FileGroup5);
			num8 += item5.Show(array5[num9], (float changeSize) =>
			{
				FileObj5.GetComponent<RectTransform>().sizeDelta = new Vector2(747f, FileObj5.GetComponent<RectTransform>().sizeDelta.y + changeSize + 20f);
				LayoutRebuilder.ForceRebuildLayoutImmediate(internalFilePanel._Obj.GetComponent<RectTransform>());
			});
		}
		string text = CardFileDialogCtrl.CheckUnLock(int.Parse(config.get_Item("cardid")), config.get_Item("file1_lock"));
		string text2 = CardFileDialogCtrl.CheckUnLock(int.Parse(config.get_Item("cardid")), config.get_Item("file2_lock"));
		string text3 = CardFileDialogCtrl.CheckUnLock(int.Parse(config.get_Item("cardid")), config.get_Item("file3_lock"));
		string text4 = CardFileDialogCtrl.CheckUnLock(int.Parse(config.get_Item("cardid")), config.get_Item("file4_lock"));
		string text5 = CardFileDialogCtrl.CheckUnLock(int.Parse(config.get_Item("cardid")), config.get_Item("file5_lock"));
		if (text != string.Empty)
		{
			FileGroup1.SetActive(value: false);
			FileTxt1.text = text;
			num = 45f + FileTxt1.preferredHeight;
			LockImage1.SetActive(value: true);
			UnLockImage1.SetActive(value: false);
		}
		else
		{
			FileGroup1.SetActive(value: true);
			FileTxt1.text = string.Empty;
			LockImage1.SetActive(value: false);
			UnLockImage1.SetActive(value: true);
		}
		if (text2 != string.Empty)
		{
			FileGroup2.SetActive(value: false);
			FileTxt2.text = text2;
			num2 = 45f + FileTxt2.preferredHeight;
			LockImage2.SetActive(value: true);
			UnLockImage2.SetActive(value: false);
		}
		else
		{
			FileGroup2.SetActive(value: true);
			FileTxt2.text = string.Empty;
			LockImage2.SetActive(value: false);
			UnLockImage2.SetActive(value: true);
		}
		if (text3 != string.Empty)
		{
			FileGroup3.SetActive(value: false);
			FileTxt3.text = text3;
			num4 = 45f + FileTxt3.preferredHeight;
			LockImage3.SetActive(value: true);
			UnLockImage3.SetActive(value: false);
		}
		else
		{
			FileGroup3.SetActive(value: true);
			FileTxt3.text = string.Empty;
			LockImage3.SetActive(value: false);
			UnLockImage3.SetActive(value: true);
		}
		if (text4 != string.Empty)
		{
			FileGroup4.SetActive(value: false);
			FileTxt4.text = text4;
			num6 = 45f + FileTxt4.preferredHeight;
			LockImage4.SetActive(value: true);
			UnLockImage4.SetActive(value: false);
		}
		else
		{
			FileGroup4.SetActive(value: true);
			FileTxt4.text = string.Empty;
			LockImage4.SetActive(value: false);
			UnLockImage4.SetActive(value: true);
		}
		if (text5 != string.Empty && text5 != "-1")
		{
			FileGroup5.SetActive(value: false);
			FileTxt5.text = text5;
			num8 = 45f + FileTxt5.preferredHeight;
			LockImage5.SetActive(value: true);
			UnLockImage5.SetActive(value: false);
		}
		else
		{
			FileGroup5.SetActive(value: true);
			FileTxt5.text = string.Empty;
			LockImage5.SetActive(value: false);
			UnLockImage5.SetActive(value: true);
		}
		if (text5 == "-1")
		{
			FileObj5.SetActive(value: false);
		}
		FileObj1.GetComponent<RectTransform>().sizeDelta = new Vector2(748f, 60f + num);
		FileObj2.GetComponent<RectTransform>().sizeDelta = new Vector2(748f, 60f + num2);
		FileObj3.GetComponent<RectTransform>().sizeDelta = new Vector2(748f, 60f + num4);
		FileObj4.GetComponent<RectTransform>().sizeDelta = new Vector2(748f, 60f + num6);
		FileObj5.GetComponent<RectTransform>().sizeDelta = new Vector2(748f, 60f + num8);
	}

	public void ShowObj(bool state)
	{
		_Obj.gameObject.SetActive(state);
	}
}
