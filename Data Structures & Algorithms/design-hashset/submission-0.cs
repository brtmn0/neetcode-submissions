public class MyHashSet {
    private List<int> array;

    public MyHashSet() {
        array = new List<int>();
    }
    
    public void Add(int key) {
        if (!this.Contains(key)) {
            this.array.Add(key);
        }
    }
    
    public void Remove(int key) {
        for (int i = 0; i < this.array.Count; i++) {
            if (this.array[i] == key) {
                this.array.RemoveAt(i);
                break;
            }
        }
    }
    
    public bool Contains(int key) {
        foreach (int number in this.array) {
            if (number == key) {
                return true;
            }
        }
        return false;
    }
}

/**
 * Your MyHashSet object will be instantiated and called as such:
 * MyHashSet obj = new MyHashSet();
 * obj.Add(key);
 * obj.Remove(key);
 * bool param_3 = obj.Contains(key);
 */