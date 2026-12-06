using System.Collections.Generic;

public interface IRecommendGoodsContent
{
	void Init(int tabId, IReadOnlyDictionary<string, string> tabConfig);
}
