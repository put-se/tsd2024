export class RandomList<T> {
    private items: T[] = [];
    private random = Math.random;

    // Adds an item randomly at the start or end
    add(item: T): void {
        if (this.random() < 0.5) {
            this.items.unshift(item); // Add to beginning
        } else {
            this.items.push(item);    // Add to end
        }
    }

    // Gets a random item up to the specified index
    get(maxIndex: number): T {
        if (this.items.length === 0) {
            throw new Error("List is empty");
        }
        // Key adapted logic:
        const boundedIndex = Math.min(maxIndex, this.items.length - 1);
        const randomIndex = Math.floor(this.random() * (boundedIndex + 1));
        return this.items[randomIndex];
    }

    get isEmpty(): boolean {
        return this.items.length === 0;
    }
}