using System;
using UnityEngine;
using UnityEngine.UI;

public class BattleEditWeatherSetting : HotBehaviour
{
	public InputField durationInput;

	public InputField minStartRoundInput;

	public InputField maxStartRoundInput;

	public InputField minIntervalInput;

	public InputField maxIntervalInput;

	public InputField startRoundsInput;

	public InputField priorityInput;

	public Dropdown weatherDropdown;

	private WeatherData _data;

	private CallbackVoid _deleteCB;

	public void Init(WeatherData data, CallbackVoid delete)
	{
		_data = data;
		_deleteCB = delete;
		Type typeFromHandle = typeof(WeatherData);
		BattleEditUtils.RefreshInput(typeFromHandle, data, durationInput, "duration", data.duration.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, minStartRoundInput, "minStartRound", data.minStartRound.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, maxStartRoundInput, "maxStartRound", data.maxStartRound.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, minIntervalInput, "minInterval", data.minInterval.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, maxIntervalInput, "maxInterval", data.maxInterval.ToString(), isInt: true);
		BattleEditUtils.RefreshInput(typeFromHandle, data, priorityInput, "priority", data.priority.ToString(), isInt: true);
		startRoundsInput.text = data.StartRoundsToString();
		startRoundsInput.onEndEdit.AddListener((string s) =>
		{
			data.startRounds = WeatherData.ParseStartRounds(s);
		});
		weatherDropdown.ClearOptions();
		weatherDropdown.AddOptions(BattleEditOtherSetting.WeatherTypeStrArr);
		weatherDropdown.value = (int)data.weatherType;
		weatherDropdown.onValueChanged.AddListener((int index) =>
		{
			data.weatherType = (Weather)index;
		});
	}

	public void OnClickDelete()
	{
		if (_deleteCB != null)
		{
			_deleteCB();
		}
		UnityEngine.Object.Destroy(gameObject);
	}
}
