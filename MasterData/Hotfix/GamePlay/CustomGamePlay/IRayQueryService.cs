using CSnap.Core;

namespace CustomGamePlay;

public interface IRayQueryService : IService
{
	int RegisterQuery(Query query);

	void GetResult(int requestId, out Query query, out QueryResult result);
}
