using Lens.Framework.UI;
using UnityEngine.Rendering.Azur;
using UnityEngine.Rendering.Azur.Quality;

namespace Azur.Gameplay.UI;

[CSPage("pageArtGM")]
public class PageArtGM : Page
{
	private QualityAgent<AzurBCSSettings> bcsAgent;

	private LSlider sliderA;

	private LSlider sliderB;

	private LSlider sliderC;

	private LTextMeshProUGUI txtA;

	private LTextMeshProUGUI txtB;

	private LTextMeshProUGUI txtC;

	public override void Created()
	{
		bcsAgent = AzurPipelineQualityIDs.BCS;
		InitUIReferences();
		LoadSettings();
		BindEvents();
	}

	private void InitUIReferences()
	{
		txtA = bind.GetComponent<LTextMeshProUGUI>("txtA");
		txtB = bind.GetComponent<LTextMeshProUGUI>("txtB");
		txtC = bind.GetComponent<LTextMeshProUGUI>("txtC");
		sliderA = bind.GetComponent<LSlider>("sliderA");
		sliderB = bind.GetComponent<LSlider>("sliderB");
		sliderC = bind.GetComponent<LSlider>("sliderC");
	}

	private void LoadSettings()
	{
		sliderA.value = bcsAgent.Data.Brightness * 0.1f;
		sliderB.value = (bcsAgent.Data.Saturation + 10f) / 20f;
		sliderC.value = (bcsAgent.Data.Contrast + 10f) / 20f;
		UpdateTextDisplay();
	}

	private void UpdateTextDisplay()
	{
		txtA.text = $"{bcsAgent.Data.Brightness:F2}";
		txtB.text = $"{bcsAgent.Data.Saturation:F2}";
		txtC.text = $"{bcsAgent.Data.Contrast:F2}";
	}

	private void BindEvents()
	{
		sliderA.onValueChanged.AddListener((float v) =>
		{
			float num = v * 10f;
			txtA.text = $"{num:F2}";
			bcsAgent.Data.Brightness = num;
		});
		sliderB.onValueChanged.AddListener((float v) =>
		{
			float num = v * 20f - 10f;
			txtB.text = $"{num:F2}";
			bcsAgent.Data.Saturation = num;
		});
		sliderC.onValueChanged.AddListener((float v) =>
		{
			float num = v * 20f - 10f;
			txtC.text = $"{num:F2}";
			bcsAgent.Data.Contrast = num;
		});
		bind.GetComponent<LButton>("btnClose").onClick.AddListener(() =>
		{
			UIManager.Close(name);
		});
		bind.GetComponent<LButton>("btnInitial").onClick.AddListener(() =>
		{
			sliderA.value = 0.1f;
			sliderB.value = 0.5f;
			sliderC.value = 0.5f;
		});
	}

	public override void OnClose()
	{
		bind.GetComponent<LButton>("btnClose").onClick.RemoveAllListeners();
		bind.GetComponent<LButton>("btnInitial").onClick.RemoveAllListeners();
		sliderA.onValueChanged.RemoveAllListeners();
		sliderB.onValueChanged.RemoveAllListeners();
		sliderC.onValueChanged.RemoveAllListeners();
		OnCloseCallback();
	}
}
