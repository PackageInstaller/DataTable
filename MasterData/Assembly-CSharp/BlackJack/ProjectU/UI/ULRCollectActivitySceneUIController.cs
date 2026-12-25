using System.Collections.Generic;
using System.Text;
using BlackJack.BJFramework.Runtime.Prefab;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Utility;
using UnityEngine;

namespace BlackJack.ProjectU.UI;

public class ULRCollectActivitySceneUIController : UIControllerBase
{
	private List<Vector3> m_bookPosList = new List<Vector3>();

	private List<Quaternion> m_bookRotationList = new List<Quaternion>();

	private List<Transform> m_bookList = new List<Transform>();

	private ParticleSystem m_treeEfx;

	private GameObject m_treeEfxObj;

	[AutoBind("./Book/TitleText1", AutoBindAttribute.InitState.NotInit, false)]
	public TextMesh m_title1Text;

	[AutoBind("./Book/TitleText2", AutoBindAttribute.InitState.NotInit, false)]
	public TextMesh m_title2Text;

	[AutoBind("./Book/DianCang01_Book_02C_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_book1;

	[AutoBind("./Book/DianCang01_Book_02B_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_book2;

	[AutoBind("./Book/DianCang01_Book_02_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public Transform m_book3;

	[AutoBind("./Tree/DianCang01_Tree_01_Stc", AutoBindAttribute.InitState.NotInit, false)]
	public GameObject m_treeEffectRoot;

	protected override void OnBindFiledsCompleted()
	{
		base.OnBindFiledsCompleted();
		m_bookPosList.Clear();
		m_bookRotationList.Clear();
		m_bookList.Clear();
		m_bookList.Add(m_book1);
		m_bookList.Add(m_book2);
		m_bookList.Add(m_book3);
		m_bookPosList.Add(m_book1.position);
		m_bookPosList.Add(m_book2.position);
		m_bookPosList.Add(m_book3.position);
		m_bookRotationList.Add(m_book1.rotation);
		m_bookRotationList.Add(m_book2.rotation);
		m_bookRotationList.Add(m_book3.rotation);
	}

	public void InitScene(string p1)
	{
		GameObject asset = AssetUtility.GetAsset<GameObject>(p1);
		if (asset != null)
		{
			m_treeEfxObj = GameObjectInstanteUtil.Instantiate(asset, m_treeEffectRoot.transform);
			m_treeEfx = m_treeEfxObj.GetComponentInChildren<ParticleSystem>();
		}
		m_treeEfxObj.SetActiveSafely(p2: false);
	}

	public void PlayTreeEfx(int p1, int p2)
	{
		if (p1 == p2)
		{
			m_treeEfxObj.SetActiveSafely(p2: true);
			if (m_treeEfx != null)
			{
				m_treeEfx.Play(withChildren: true);
			}
		}
	}

	public void UpdateView(int p1)
	{
		ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(p1);
		ConfigDataULRCollectUIComplement configDataULRCollectUIComplement = ConfigDataLoader.Instance.GetConfigDataULRCollectUIComplement(p1);
		StringBuilder stringBuilder = new StringBuilder();
		string characterStoryName = configDataULRCollectUIComplement.CharacterStoryName;
		for (int i = 0; i < characterStoryName.Length; i++)
		{
			char value = characterStoryName.get_Chars(i);
			stringBuilder.Append(value);
			stringBuilder.Append("\n");
		}
		m_title1Text.text = stringBuilder.ToString();
		stringBuilder.Remove(0, stringBuilder.Length);
		characterStoryName = configDataUnrealSeaInfo.Name;
		for (int i = 0; i < characterStoryName.Length; i++)
		{
			char value2 = characterStoryName.get_Chars(i);
			stringBuilder.Append(value2);
			stringBuilder.Append("\n");
		}
		m_title2Text.text = stringBuilder.ToString();
		int num = int.Parse(configDataULRCollectUIComplement.BookImage.Substring(configDataULRCollectUIComplement.BookImage.Length - 1)) - 1;
		for (int j = 0; j < m_bookList.Count; j++)
		{
			if (num >= m_bookList.Count)
			{
				num -= m_bookList.Count;
			}
			m_bookList.get_Item(num).position = m_bookPosList.get_Item(j);
			m_bookList.get_Item(num).rotation = m_bookRotationList.get_Item(j);
			num++;
		}
	}
}
