using UnityEngine;

public class ComponentPoolParameter
{
	private int _maxNumbers;

	private int _preloadNumbers;

	public int MaxNumbers => _maxNumbers;

	public int PreloadNumbers => _preloadNumbers;

	public ComponentPoolParameter(int in_maxNumbers, int in_preloadNumbers)
	{
		_maxNumbers = in_maxNumbers;
		_preloadNumbers = in_preloadNumbers;
		if (_maxNumbers > 0)
		{
			_preloadNumbers = Mathf.Min(_maxNumbers, in_preloadNumbers);
		}
	}
}
