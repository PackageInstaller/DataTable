using BlackJack.ProjectU.Scene;
using UnityEngine;
using UnityEngine.UI;

namespace BlackJack.ProjectU.UI;

public class TestMorphCanvas : MonoBehaviour
{
	private ActorMorphAnimator animCtrl;

	private ActorMorphEyeController eyeCtrl;

	private ActorMorphMouthController mouthCtrl;

	public GameObject faceObj;

	public Slider fadeTimeSlider;

	public Text fadeTimeText;

	public Button randomPlayBtn;

	public Button startTalkBtn;

	public Button stopTalkBtn;

	public GameObject btnPrefab;

	private void Start()
	{
		animCtrl = faceObj.GetComponent<ActorMorphAnimator>();
		eyeCtrl = faceObj.GetComponent<ActorMorphEyeController>();
		mouthCtrl = faceObj.GetComponent<ActorMorphMouthController>();
		btnPrefab.SetActive(value: true);
		foreach (ActorMorphAnimClipInfo clipInfo in animCtrl.clipInfoList)
		{
			GameObject gameObject = Object.Instantiate(btnPrefab, btnPrefab.transform.parent);
			Button component = gameObject.GetComponent<Button>();
			Text component2 = gameObject.transform.Find("Text").GetComponent<Text>();
			string clipName = clipInfo.name;
			component2.text = clipName;
			component.onClick.AddListener(() =>
			{
				animCtrl.Play(clipName, fadeTimeSlider.value);
			});
		}
		btnPrefab.SetActive(value: false);
		SetFadeTimeText(fadeTimeSlider.value);
		fadeTimeSlider.onValueChanged.AddListener(OnSliderChanged);
		randomPlayBtn.onClick.AddListener(OnRandomBtnClicked);
		startTalkBtn.onClick.AddListener(OnStartTalkBtnClicked);
		stopTalkBtn.onClick.AddListener(OnStopTalkBtnClicked);
		animCtrl.Init();
		eyeCtrl.Init();
		mouthCtrl.Init();
	}

	private void OnRandomBtnClicked()
	{
		int index = Random.Range(0, animCtrl.clipInfoList.Count);
		animCtrl.Play(animCtrl.clipInfoList.get_Item(index).name, fadeTimeSlider.value);
	}

	private void OnStartTalkBtnClicked()
	{
		mouthCtrl.StartTalk();
	}

	private void OnStopTalkBtnClicked()
	{
		mouthCtrl.StopTalk();
	}

	private void OnSliderChanged(float _1)
	{
		SetFadeTimeText(_1);
	}

	private void SetFadeTimeText(float _1)
	{
		fadeTimeText.text = _1.ToString();
	}
}
