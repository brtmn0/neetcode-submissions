public class MyHashMap {
    // Elke rij bevat [key, value]
    private int[][] valuepairs;
    private const int Size = 10000;

    public MyHashMap() {
        // Initialiseer de buitenste array met een vaste grootte
        this.valuepairs = new int[Size][];
    }
    
    private int GetIndex(int key) {
        int index = key % Size;
        // Zoek door zolang de plek bezet is door een ANDERE key (collision)
        while (valuepairs[index] != null && valuepairs[index][0] != key) {
            index = (index + 1) % Size;
        }
        return index;
    }

    public void Put(int key, int value) {
        int index = GetIndex(key);
        // Sla een nieuwe array van lengte 2 op: [key, value]
        valuepairs[index] = new int[] { key, value };
    }
    
    public int Get(int key) {
        int index = GetIndex(key);
        if (valuepairs[index] == null) {
            return -1; // Niet gevonden (standaard eis bij LeetCode 706)
        }
        return valuepairs[index][1];
    }
    
    public void Remove(int key) {
        int index = GetIndex(key);
        if (valuepairs[index] != null) {
            // Let op: bij simpele open addressing markeren we hem vaak als verwijderd
            // zodat de zoekketen voor andere keys niet breekt.
            valuepairs[index] = new int[] { -1, -1 }; 
        }
    }
}
