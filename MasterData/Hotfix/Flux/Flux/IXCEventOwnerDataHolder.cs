namespace Flux;

public interface IXCEventOwnerDataHolder
{
	int XCEventCount();

	XCEvent GetXCEvent(int index);
}
