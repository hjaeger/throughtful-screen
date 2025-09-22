namespace Thoughtful.Screen.PackageSorter;

public class Sorter
{
	private const int DimensionThresholdCm = 150;
	private const long VolumeThresholdCm3 = 1_000_000;
	private const int HeavyThresholdKg = 20;
	
    public static string Sort(long? width, long? height, long? length, long? mass)
    {
		
		
        if(width is null || height is null || length is null || mass is null)
            return StringifyStackType(StackType.Rejected);
		
        if(width <= 0 || height <= 0 || length <= 0 || mass <= 0)
            return StringifyStackType(StackType.Rejected);
		
		
        var isBulky = width >= DimensionThresholdCm || 
                      height >= DimensionThresholdCm || 
                      length >= DimensionThresholdCm || 
                      IsBulkyByVolume((long)width, (long)height, (long)length);
		
        var isHeavy = mass.Value >= HeavyThresholdKg;
		
        if(isBulky && isHeavy)
            return StringifyStackType(StackType.Rejected);
		
        if(isBulky || isHeavy)
            return StringifyStackType(StackType.Special);
		
        return StringifyStackType(StackType.Standard);
    }
    
    private static bool IsBulkyByVolume(long w, long h, long l)
    {
	    try
	    {
		    checked
		    {
			    var volume = w * h * l;
			    var value = volume >= VolumeThresholdCm3;
			    return value;
		    }
	    }
	    catch(OverflowException)
	    {
		    return true;
	    }
    }
	
    private static string StringifyStackType(StackType stackType) => stackType switch
    {
	    StackType.Standard => "STANDARD",
	    StackType.Special => "SPECIAL",
	    StackType.Rejected => "REJECTED",
	    _ => "REJECTED"
    };
}