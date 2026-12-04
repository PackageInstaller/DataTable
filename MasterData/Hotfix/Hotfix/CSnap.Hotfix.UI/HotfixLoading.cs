using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Hotfix.UI;

public class HotfixLoading : MonoBehaviour
{
	public Transform groupProgress;

	public TextMeshProUGUI content;

	public TextMeshProUGUI version;

	public TextMeshProUGUI title;

	public TextMeshProUGUI percentProgress;

	public TextMeshProUGUI speed;

	public Slider slider;

	public void Awake()
	{
		content.text = "";
		version.text = "";
	}
}
