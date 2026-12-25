using BlackJack.ProjectU.Common;
using UnityEngine;

public class UIWorldTest : MonoBehaviour
{
	public RectTransform mObj;

	public int m_int = 1;

	public PropertiesCalculaterNoCache m_propertiesCalculater;

	public CharacterWeaponEnhancePropertiesProvider m_enhanceProvider;

	private void Awake()
	{
		Debug.LogError("=============UIWorldTest  ====================");
	}

	private void Update()
	{
	}

	private void OnGUI()
	{
		GUI.Button(new Rect(200f, 200f, 100f, 100f), "天禄纳财");
	}
}
